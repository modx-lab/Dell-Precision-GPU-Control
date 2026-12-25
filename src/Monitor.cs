using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using WF = System.Windows.Forms;

// Датчики NVAPI, раскладка данных из LibreHardwareMonitor
static class Thermal
{
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [DllImport("nvapi64.dll", CallingConvention = CallingConvention.Cdecl)]
    static extern IntPtr nvapi_QueryInterface(uint id);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int Simple();
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int Enumerate([Out] IntPtr[] handles, out int count);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int Bus(IntPtr handle, out uint bus);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int Sensors(IntPtr handle, [In, Out] int[] values);
    // Причины ограничения частоты (PerfCap Reason)
    static int Limits(IntPtr gpu)
    {
        var read = Function<Sensors>(0x3D358A0C);
        int[] data = new int[340];
        data[0] = (1 << 16) | (data.Length * sizeof(int));
        return read != null && read(gpu, data) == 0 ? data[4] & 31 : -1;
    }
    static T Function<T>(uint id) where T : class
    {
        IntPtr p = nvapi_QueryInterface(id);
        return p == IntPtr.Zero ? null : Marshal.GetDelegateForFunctionPointer(p, typeof(T)) as T;
    }

    public static double Read(string pci, bool temperature, out string memoryType, out int limits)
    {
        memoryType = "—"; limits = -1;
        uint wanted;
        var parts = pci.Split(':');
        if (parts.Length != 3 || !uint.TryParse(parts[1], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out wanted)) return double.NaN;
        try
        {
            var start = Function<Simple>(0x0150E828);
            var stop = Function<Simple>(0xD22BDD7E);
            if (start == null || stop == null || start() != 0) return double.NaN;
            try
            {
                var list = Function<Enumerate>(0xE5AC921F);
                var bus = Function<Bus>(0x1BE0B8E5);
                var read = Function<Sensors>(0x65FE3AAD);
                var handles = new IntPtr[64];
                int count;
                if (list == null || bus == null || list(handles, out count) != 0) return double.NaN;
                for (int i = 0; i < count; i++)
                {
                    uint id;
                    if (bus(handles[i], out id) != 0 || id != wanted) continue;
                    // NvAPI_GPU_GetRamType
                    var ram = Function<Bus>(0x57F7CAAC);
                    uint kind;
                    if (ram != null && ram(handles[i], out kind) == 0)
                    {
                        switch (kind)
                        {
                            case 8: memoryType = "GDDR5"; break;
                            case 10: memoryType = "GDDR5X"; break;
                            case 14: memoryType = "GDDR6"; break;
                        }
                    }
                    limits = Limits(handles[i]);
                    if (!temperature || read == null) break;
                    int[] data = new int[2 + 8 + 32];
                    data[0] = (2 << 16) | (data.Length * sizeof(int));
                    data[1] = 3;
                    if (read(handles[i], data) != 0) break;
                    // data[10] ядро, data[11] Hot Spot
                    double hot = data[11] / 256.0;
                    if (hot > 0 && hot < 150 && data[11] >= data[10]) return hot;
                }
            }
            finally { stop(); }
        }
        catch (DllNotFoundException) { }
        catch (EntryPointNotFoundException) { }
        catch (BadImageFormatException) { }
        return double.NaN;
    }
}

// Сведения о ноутбуке и Windows
static class Machine
{
    [DllImport("kernel32.dll")] static extern bool GetPhysicallyInstalledSystemMemory(out long kb);
    const string Board = @"HKEY_LOCAL_MACHINE\HARDWARE\DESCRIPTION\System\", Setup = @"HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Windows NT\CurrentVersion";
    public static readonly string Cpu = Clean(Regex.Replace(Value(Board + @"CentralProcessor\0","ProcessorNameString"),@"\((R|TM)\)|^\d+th Gen | CPU\b| @.*$",""));
    public static readonly string Bios = Clean(Value(Board + "BIOS","BIOSVersion")), Windows = Edition(), Build = Release();
    public static readonly double Ram = Installed();

    static string Value(string key, string name) { return Convert.ToString(Microsoft.Win32.Registry.GetValue(key,name,"")); }
    static string Clean(string s) { s = Regex.Replace(s,@"\s+"," ").Trim(); return s.Length == 0 ? "—" : s; }
    static double Installed() { long kb; return GetPhysicallyInstalledSystemMemory(out kb) ? kb / 1048576.0 : double.NaN; }
    // В реестре Windows 11 тоже названа Windows 10
    static string Edition()
    {
        int build; string name = Value(Setup,"ProductName").Replace("Windows ","");
        if (int.TryParse(Value(Setup,"CurrentBuild"),out build) && build >= 22000 && name.StartsWith("10 ")) name = "11 " + name.Substring(3);
        return Clean(name);
    }
    static string Release()
    {
        string version = Value(Setup,"DisplayVersion"), build = Value(Setup,"CurrentBuild"), patch = Value(Setup,"UBR");
        return Clean((version.Length > 0 ? version + ", " : "") + build + (patch.Length > 0 ? "." + patch : ""));
    }
    public static string Supply()
    {
        var s = WF.SystemInformation.PowerStatus;
        if (s.PowerLineStatus == WF.PowerLineStatus.Online) return L.T("От сети");
        if (s.PowerLineStatus != WF.PowerLineStatus.Offline) return "—";
        return L.T("Батарея") + (s.BatteryLifePercent <= 1 ? " " + Math.Round(s.BatteryLifePercent * 100) + " %" : "");
    }
}

partial class Ui
{
    const string Basic = "power.draw,temperature.gpu,utilization.gpu,clocks.gr,clocks.mem";
    const string Extra = ",memory.used,memory.total,utilization.memory,utilization.encoder,utilization.decoder";
    const string Reasons = ",clocks_event_reasons.sw_power_cap,clocks_event_reasons.hw_thermal_slowdown,clocks_event_reasons.sw_thermal_slowdown,clocks_event_reasons.hw_power_brake_slowdown,clocks_event_reasons.gpu_idle,clocks_event_reasons.hw_slowdown";
    string query = Basic + Extra + Reasons;
    // Старые драйверы знают не все поля
    string ReadMetrics()
    {
        string result = "";
        foreach (string fields in new[] { query, Basic + Extra + Reasons.Replace("clocks_event", "clocks_throttle"), Basic + Extra, Basic + ",memory.used,memory.total", Basic }.Distinct())
        {
            int code = Sys.Exec("nvidia-smi.exe", "-i 0 --query-gpu=" + fields + " --format=csv,noheader,nounits", out result);
            if (code == 0) { query = fields; return result; }
            if (code != 2 && result.IndexOf("not a valid field", StringComparison.OrdinalIgnoreCase) < 0) break;
        }
        return result;
    }

    string adapter = "", pci = "";
    static string Field(string report, string name)
    {
        foreach (string row in report.Split('\n'))
        {
            int sep = row.IndexOf(':');
            if (sep > 0 && row.Substring(0, sep).Trim() == name)
                return row.Substring(sep + 1).Trim().Split('[')[0].Trim();
        }
        return "—";
    }
    double total = double.NaN, currentTemp = double.NaN, currentPower = double.NaN, load = double.NaN;
    double hotSpot = double.NaN, slowdown = double.NaN, encoder = double.NaN, decoder = double.NaN;
    string vram = "—", activity = "Активна";
    int caps;
    // Биты причин ограничения
    const int Pwr = 1, Thrm = 2, Idle = 16, Hardware = 32;

    // Номера датчиков
    const int iCore = 0, iMemory = 1, iLoad = 2, iBus = 3, iVram = 4, iTemp = 5, iHot = 6, iPower = 7;
    static readonly string[] Formats = { "0", "0", "0", "0", "0.0", "0", "0", "0.0" };
    readonly double[] now = Enumerable.Repeat(double.NaN, 8).ToArray();
    readonly Samples[] stats = Enumerable.Range(0, 8).Select(i => new Samples()).ToArray();
    // Мин., сред. и макс. датчика
    sealed class Samples
    {
        public double Min = double.NaN, Mean = double.NaN, Max = double.NaN;
        long count;
        public void Clear() { Min = Mean = Max = double.NaN; count = 0; }
        public void Add(double v)
        {
            if (double.IsNaN(v)) return;
            if (count == 0) { Min = Max = v; Mean = 0; }
            Max = Math.Max(v, Max);
            Min = Math.Min(v, Min);
            Mean += (v - Mean) / ++count;
        }
    }
    static string Cell(double v, int i) { return double.IsNaN(v) ? "—" : v.ToString(Formats[i]); }
    string Summary(string name, int i, string unit)
    {
        Samples s = stats[i];
        return "\n" + name + "   " + (double.IsNaN(s.Max) ? "—" : Cell(s.Min,i) + " / " + Cell(s.Mean,i) + " / " + Cell(s.Max,i) + " " + unit);
    }

    static readonly string[] CapCodes = { "Pwr", "Thrm", "VRel", "VOp", "Idle", "HW" };
    static readonly string[] CapNames = { "Предел мощности", "Ограничение по температуре", "Ограничение по надёжному напряжению", "Ограничение по рабочему напряжению", "Низкая нагрузка", "Аппаратное ограничение" };
    string CapText(int mask) { return asleep || mask == 0 ? "—" : string.Join(", ", CapCodes.Where((s, i) => (mask >> i & 1) != 0)); }
    string CapTip() { return "PerfCap Reason" + (asleep || caps == 0 ? "" : string.Concat(CapCodes.Select((s, i) => (caps >> i & 1) == 0 ? "" : "\n" + s + ": " + L.T(CapNames[i])))); }
    internal static int ReasonMask(string[] f)
    {
        Func<int,bool> on = i => i < f.Length && f[i].Trim() == "Active";
        bool power = on(10) || on(13), heat = on(11) || on(12);
        return (power ? Pwr : 0) | (heat ? Thrm : 0) | (on(14) ? Idle : 0) | (on(15) && !on(11) && !on(13) ? Hardware : 0);
    }
    // С этой температуры показание красное
    double HotLine { get { return double.IsNaN(slowdown) ? 90 : Math.Min(90, slowdown - 5); } }

    string memoryType = "—", infoText = "";
    static readonly Version CurrentVersion = new Version(Assembly.GetExecutingAssembly().GetName().Version.ToString(3));
    void ShowInfo()
    {
        string version = "Dell Precision GPU Control  ·  v" + CurrentVersion;
        F<TextBlock>("Version").Text = version + "  ·  GPL-3.0";
        F<TextBlock>("InfoGpu").Text = gpu.Text;
        F<TextBlock>("InfoLaptop").Text = laptop.Text;
        string driver = Field(adapter, "KMD Version");
        int boostStatus = Sys.BoostState();
        var system = new Dictionary<string,string> {
            { L.T("Процессор"), Machine.Cpu },
            { L.T("ОЗУ"), Fmt(Machine.Ram,L.T("ГБ")) },
            { "Windows", Machine.Windows },
            { L.T("Сборка Windows"), Machine.Build },
            { "BIOS", Machine.Bios },
            { L.T("Питание"), Machine.Supply() }
        };
        var rows = new Dictionary<string,string> {
            { L.T("Архитектура"), Field(adapter,"Product Architecture") },
            { L.T("Драйвер NVIDIA"), driver == "—" ? Field(adapter,"Driver Version") : driver },
            { "VBIOS", Field(adapter,"VBIOS Version") },
            { "PCI", pci.Length == 0 ? "—" : pci },
            { L.T("Видеопамять"), Fmt(total, L.T("МиБ")) },
            { L.T("Тип видеопамяти"), memoryType },
            { L.T("Максимальная частота ядра"), Sys.HasMaxClock ? Fmt(Sys.MaxClock,L.T("МГц")) : "—" },
            { L.T("Частоты памяти"), steps.Length < 2 ? "—" : string.Join(" / ", steps.Skip(1)) + L.T(" МГц") },
            { L.T("Порог троттлинга"), Fmt(slowdown,"°C") },
            { L.T("Макс. мощность"), Fmt(Num(Field(adapter,"Max Power Limit").Replace(" W","")), L.T("Вт")) },
            { L.T("Текущий предел мощности"), !asleep && watts > 0 ? Fmt(watts,L.T("Вт")) : "—" },
            { "Dynamic Boost", boostStatus < 0 ? "—" : L.T(boostStatus == 0 ? "Отключён" : "Включён") },
            { "Hot Spot", asleep ? "—" : Fmt(hotSpot,"°C") }
        };
        F<ItemsControl>("Machine").ItemsSource = system;
        F<ItemsControl>("Details").ItemsSource = rows;
        F<ItemsControl>("cApp").ItemsSource = new Dictionary<string,string> { { L.T("Версия"), CurrentVersion.ToString() }, { L.T("Лицензия"), "GPL-3.0" } };
        infoText = string.Join(Environment.NewLine, new[] { version, "", laptop.Text }
            .Concat(system.Select(row => row.Key + ": " + row.Value)).Concat(new[] { "", gpu.Text })
            .Concat(rows.Select(row => row.Key + ": " + row.Value)));
    }

    internal static string Activity(string[] f, double u, double powerDraw, double coreClock, bool overheat)
    {
        if (overheat) return "Перегрев";
        Func<int,bool> busyEngine = i => i < f.Length && Num(f[i]) > 0;
        bool working = u > 0 || busyEngine(7) || busyEngine(8) || busyEngine(9);
        // Карта занята, хотя замер показал 0 %
        bool elevated = powerDraw >= 15 && coreClock >= 800;
        if (working || elevated) return "Активна";
        return u == 0 || f.Length > 14 && f[14].Trim() == "Active" ? "Простой" : "Активна";
    }

    void DisplayMetrics(string[] f, double p, double t, double c, double u, int perf)
    {
        currentTemp = t; currentPower = p; load = u;
        int reported = ReasonMask(f);
        caps = perf < 0 ? reported : perf | reported & Hardware;
        activity = Activity(f,u,p,c,((caps | reported) & Thrm) != 0 && t >= HotLine);
        Func<int,double> value = i => i < f.Length ? Num(f[i]) : double.NaN;
        if (!double.IsNaN(value(6))) total = value(6);
        encoder = value(8); decoder = value(9);
        double[] sample = { c, value(4), u, value(7), value(5) / 1024, t, hotSpot, p };
        for (int i = 0; i < sample.Length; i++) { now[i] = sample[i]; stats[i].Add(sample[i]); }
        ShowStats();
    }

    void ResetStats()
    {
        for (int i = 0; i < stats.Length; i++) { stats[i].Clear(); if (!asleep) stats[i].Add(now[i]); }
        ShowStats(); ShowTable();
    }

    void ShowStats()
    {
        double p = now[iPower], t = now[iTemp];
        string w = L.T("Вт"), mhz = L.T("МГц"), gib = L.T("ГиБ"), head = L.T("Мин. / сред. / макс.");
        vram = double.IsNaN(now[iVram]) || double.IsNaN(total) ? "—" : string.Format("{0:0.#} / {1:0.#} {2}", now[iVram], total/1024, gib);
        power.Set(p, "0.0", w, watts > 0 ? L.T("предел ") + Fmt(watts,w) : " ", watts, false);
        temp.Set(t, "0", "°C", L.T("макс. ") + Fmt(Math.Round(stats[iTemp].Max),"°C"), 100, t >= HotLine);
        F<Run>("Hot").Text = " / " + (double.IsNaN(hotSpot) ? "—" : hotSpot.ToString("0") + "°");
        core.Set(now[iCore], "0", mhz, L.T("память ") + Fmt(now[iMemory], mhz), Sys.MaxClock, false);
        use.Set(now[iLoad], "0", "%", "VRAM " + vram, 100, false);
        F<Run>("Bus").Text = " / " + Fmt(now[iBus],"%");
        var cards = F<UniformGrid>("Stats").Children;
        string power1 = Summary(L.T("Мощность"),iPower,w), temp1 = Summary("GPU",iTemp,"°C") + Summary("Hot Spot",iHot,"°C");
        string clock1 = Summary(L.T("Ядро"),iCore,mhz) + Summary(L.T("Видеопамять"),iMemory,mhz);
        string load1 = Summary("GPU",iLoad,"%") + Summary(L.T("Шина VRAM"),iBus,"%") + Summary("VRAM",iVram,gib);
        string engines = "NVENC   " + Fmt(encoder,"%") + "\nNVDEC   " + Fmt(decoder,"%");
        ((Border)cards[0]).ToolTip = head + power1;
        ((Border)cards[1]).ToolTip = head + temp1 + "\n\n" + L.T("Порог троттлинга") + "   " + Fmt(slowdown,"°C");
        ((Border)cards[2]).ToolTip = head + clock1 + "\n\n" + L.T("Максимальная частота ядра") + "   " + (Sys.HasMaxClock ? Fmt(Sys.MaxClock,mhz) : "—") +
            "\n" + L.T("Ядро / видеопамять, МГц") + "   " + (limit > 0 && !refused ? limit.ToString() : "—") + " / " +
            (memoryLimit > 0 ? memoryLimit.ToString() : L.T("Авто"));
        ((Border)cards[3]).ToolTip = head + load1 + "\n\nGPU: " + L.T("доля времени, когда видеокарта выполняла хотя бы одну задачу") +
            "\n" + L.T("Шина VRAM") + ": " + L.T("доля времени, когда шло чтение или запись видеопамяти") + "\n\n" + engines;
        F<TextBlock>("SleepMax").Text = double.IsNaN(stats[iTemp].Max) ? "" : L.T("Максимум: ") + Fmt(Math.Round(stats[iTemp].Max),"°C") + ", " + Fmt(stats[iPower].Max,w);
        F<TextBlock>("SleepMax").Visibility = Show(!double.IsNaN(stats[iTemp].Max));
        F<Border>("Sleep").ToolTip = head + temp1 + power1 + clock1 + load1;
        rowTips[iTemp] = L.T("Порог троттлинга") + "   " + Fmt(slowdown,"°C");
        rowTips[iLoad] = "GPU: " + L.T("доля времени, когда видеокарта выполняла хотя бы одну задачу") + "\n" + engines;
        rowTips[iBus] = L.T("Шина VRAM") + ": " + L.T("доля времени, когда шло чтение или запись видеопамяти");
    }

    int trayMode, batteryMode, activeProfile, acClock, acMemory;
    bool restorePending, applyingAutomatic, refreshAfterFailure, autoRestore = true;
    int resumeAttempts;
    void Options()
    {
        autoRestore = Sys.Read("AutoRestore",1) != 0;
        var restore = F<CheckBox>("Restore");
        restore.IsChecked = autoRestore;
        restore.Click += delegate {
            autoRestore = restore.IsChecked == true;
            if (!autoRestore) restorePending = false;
            SaveOption("AutoRestore",autoRestore ? 1 : 0);
        };
        F<Button>("CopyInfo").Click += async delegate {
            var button = F<Button>("CopyInfo");
            button.IsEnabled = false;
            try { Clipboard.SetText(infoText); button.Content = L.T("Скопировано"); }
            catch (ExternalException) { button.Content = L.T("Буфер обмена занят"); }
            await Task.Delay(1800);
            button.Content = L.T("Скопировать информацию");
            button.IsEnabled = true;
        };
        SetupUpdates();
        trayMode = Math.Max(0,Math.Min(3,Sys.Read("TrayMode",0)));
        batteryMode = Math.Max(0,Math.Min(3,Sys.Read("BatteryMode",0)));
        F<RadioButton>("Tray"+trayMode).IsChecked = true;
        F<RadioButton>("Battery"+batteryMode).IsChecked = true;
        for (int i=0;i<4;i++)
        {
            int choice = i;
            F<RadioButton>("Tray"+i).Click += delegate {
                trayMode=choice; SaveOption("TrayMode",choice); UpdateStatus(); next=DateTime.Now;
            };
            F<RadioButton>("Battery"+i).Click += async delegate {
                batteryMode=choice; SaveOption("BatteryMode",choice);
                if (ready) await CheckPower();
            };
        }
        Microsoft.Win32.SystemEvents.PowerModeChanged += OnPowerMode;
    }
    void SaveOption(string name,int value)
    {
        try { Sys.Write(name,value); }
        catch(Exception e) { Say(L.T("Не удалось сохранить параметр: ") + e.Message); }
    }
    void OnPowerMode(object sender, Microsoft.Win32.PowerModeChangedEventArgs e)
    {
        if (e.Mode == Microsoft.Win32.PowerModes.Suspend || win.Dispatcher.HasShutdownStarted) return;
        win.Dispatcher.BeginInvoke(new Action(delegate {
            if (e.Mode == Microsoft.Win32.PowerModes.Resume)
            {
                restorePending = autoRestore; resumeAttempts = 0; adapter = ""; query = Basic + Extra + Reasons;
            }
            next = DateTime.Now;
            ShowBar();
        }));
    }
    // 0 сеть, 1–3 профиль для батареи
    int Profile()
    {
        var line = WF.SystemInformation.PowerStatus.PowerLineStatus;
        if (batteryMode == 0 || line == WF.PowerLineStatus.Online) return 0;
        return line == WF.PowerLineStatus.Offline ? batteryMode : activeProfile;
    }
    // Смена профиля при переходе на батарею и обратно
    async Task CheckPower()
    {
        if (working || boosting || applyingAutomatic || busy) return;
        int profile = Profile();
        if (profile == activeProfile && !restorePending) return;
        if (Sys.Asleep()) return;
        bool change = profile != activeProfile;
        int target = change ? (profile == 1 ? fQuiet : profile == 2 ? fMid : profile == 3 ? 0 : acClock) : requested;
        int mem = change ? (profile == 0 ? acMemory : target == 0 ? 0 : presetMemory) : memoryLimit;
        restorePending = false;
        if (!change && target == 0 && mem == 0) return;
        if (change) resumeAttempts = 0;
        applyingAutomatic = true;
        activeProfile = profile;
        SetSliders(target,mem);
        await Apply(target,mem,true);
        applyingAutomatic = false;
        if (autoRestore && refused && !unsupported && !change && ++resumeAttempts < 3) restorePending = true;
        else resumeAttempts = 0;
    }

    [DllImport("user32.dll")] static extern bool DestroyIcon(IntPtr handle);
    System.Drawing.Icon numeric;
    string lastNumber;
    // Цифры без фона, как в ThrottleStop
    static System.Drawing.Bitmap Digits(string text, int size, System.Drawing.Brush color)
    {
        var bmp = new System.Drawing.Bitmap(size,size);
        using (var format = System.Drawing.StringFormat.GenericTypographic)
        using (var draw = System.Drawing.Graphics.FromImage(bmp))
        {
            draw.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SingleBitPerPixelGridFit;
            for (int px = (int)Math.Round(size / 1.2); ; px--)
                using (var font = new System.Drawing.Font("Arial",px,System.Drawing.GraphicsUnit.Pixel))
                {
                    float width = draw.MeasureString(text,font,System.Drawing.PointF.Empty,format).Width;
                    if (width > size + 0.5f && px > 6) continue;
                    float x = (float)Math.Round((size - width) / 2);
                    draw.DrawString(text,font,color,x,0,format);
                    // Выравнивание по высоте цифр
                    var rows = Enumerable.Range(0,size).Where(y => Enumerable.Range(0,size).Any(i => bmp.GetPixel(i,y).A > 0)).ToList();
                    int top = rows[0], height = rows[rows.Count - 1] - top + 1;
                    draw.Clear(System.Drawing.Color.Transparent);
                    draw.DrawString(text,font,color,x,(size - height) / 2 - top,format);
                    return bmp;
                }
        }
    }
    // Число вместо значка в трее
    void SetTray(System.Drawing.Icon fallback)
    {
        double value = trayMode == 1 ? currentTemp : trayMode == 2 ? currentPower : load;
        if (trayMode == 0 || asleep || double.IsNaN(value)) { tray.Icon = fallback; return; }
        string label = value.ToString("0");
        if (label != lastNumber)
        {
            // На светлой панели задач зелёный темнее
            object light = Microsoft.Win32.Registry.GetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize","SystemUsesLightTheme",0);
            var color = light is int && (int)light != 0 ? System.Drawing.Brushes.Green : System.Drawing.Brushes.Lime;
            using (var bmp = Digits(label,WF.SystemInformation.SmallIconSize.Width,color))
            {
                IntPtr h = bmp.GetHicon();
                var old = numeric;
                try { numeric = (System.Drawing.Icon)System.Drawing.Icon.FromHandle(h).Clone(); }
                finally { DestroyIcon(h); }
                tray.Icon = numeric;
                if (old != null) old.Dispose();
                lastNumber = label;
            }
        }
        else tray.Icon = numeric;
    }
}
