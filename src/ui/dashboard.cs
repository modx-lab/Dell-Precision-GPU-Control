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

partial class Ui
{
    readonly SensorReader sensors = new SensorReader();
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
    const int Pwr = 1, Thrm = 2, Idle = 16, Hardware = 32, Clock = 64;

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

    static readonly string[] CapCodes = { "Pwr", "Thrm", "VRel", "VOp", "Idle", "HW", "Clk" };
    static readonly string[] CapNames = { "Предел мощности", "Ограничение по температуре", "Ограничение по надёжному напряжению", "Ограничение по рабочему напряжению", "Низкая нагрузка", "Аппаратное ограничение", "Частота достигла установленного предела" };
    string shownCaps;
    // Метки: зелёная норма, жёлтая внимание, красная проблема, серая простой
    internal static string CapColor(int bit, bool overheat)
    {
        return bit == Hardware || bit == Thrm && overheat ? "Alarm" : bit == Thrm ? "Warn" : bit == Idle ? "Rest" : "Good";
    }
    void ShowCaps()
    {
        int mask = asleep ? 0 : caps; bool hot = activity == "Перегрев";
        string tip = CapTip(), state = mask + "|" + hot + "|" + tip;
        if (state == shownCaps) return;
        shownCaps = state;
        foreach (string name in new[] { "Caps", "cCaps" })
        {
            StackPanel line = F<StackPanel>(name);
            line.Children.Clear(); line.ToolTip = tip;
            if (mask == 0) line.Children.Add(new TextBlock { Text = "—", VerticalAlignment = VerticalAlignment.Center });
            for (int i = 0; i < CapCodes.Length; i++)
            {
                if ((mask >> i & 1) == 0) continue;
                string color = CapColor(1 << i, hot);
                TextBlock code = new TextBlock { Text = CapCodes[i], FontSize = 12, VerticalAlignment = VerticalAlignment.Center };
                Border pill = new Border { Child = code, Padding = new Thickness(7, 0, 7, 0), Margin = new Thickness(line.Children.Count == 0 ? 0 : 5, 0, 0, 0) };
                code.SetResourceReference(TextBlock.ForegroundProperty, color);
                pill.SetResourceReference(Border.BackgroundProperty, color + "Bg");
                pill.SetResourceReference(Border.CornerRadiusProperty, "RPill");
                line.Children.Add(pill);
            }
        }
    }
    string CapTip() { return "PerfCap Reason" + (asleep || caps == 0 ? "" : string.Concat(CapCodes.Select((s, i) => (caps >> i & 1) == 0 ? "" : "\n" + s + ": " + L.T(CapNames[i])))); }
    internal static int ReasonMask(ClockEvents flags)
    {
        bool power = (flags & (ClockEvents.Power | ClockEvents.Brake)) != 0;
        bool heat = (flags & (ClockEvents.HardwareHeat | ClockEvents.SoftwareHeat)) != 0;
        bool hardware = (flags & (ClockEvents.Hardware | ClockEvents.HardwareHeat | ClockEvents.Brake)) == ClockEvents.Hardware;
        return (power ? Pwr : 0) | (heat ? Thrm : 0) | ((flags & ClockEvents.Idle) != 0 ? Idle : 0) | (hardware ? Hardware : 0);
    }
    // Под нагрузкой драйвер отвечает Idle, если частоту держит предел программы
    internal static int CapMask(int perf, int reported, bool active, bool atLimit)
    {
        int mask = perf < 0 ? reported : perf | reported & (Hardware | Pwr);
        if (!active || (mask & Idle) == 0) return mask;
        mask &= ~Idle;
        return mask == 0 && atLimit ? Clock : mask;
    }
    // С этой температуры показание красное
    double HotLine { get { return double.IsNaN(slowdown) ? 90 : Math.Min(90, slowdown - 5); } }

    string memoryType = "—", infoText = "";
    static readonly Version CurrentVersion = new Version(Assembly.GetExecutingAssembly().GetName().Version.ToString(3));
    void ShowInfo()
    {
        string version = "Dell Precision GPU Control  ·  v" + CurrentVersion;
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
        F<ItemsControl>("AppInfo").ItemsSource = new Dictionary<string,string> { { L.T("Версия"), CurrentVersion.ToString() }, { L.T("Лицензия"), "GPL-3.0" } };
        infoText = string.Join(Environment.NewLine, new[] { version, "", laptop.Text }
            .Concat(system.Select(row => row.Key + ": " + row.Value)).Concat(new[] { "", gpu.Text })
            .Concat(rows.Select(row => row.Key + ": " + row.Value)));
    }

    internal static string Activity(GpuMetrics m, bool overheat)
    {
        if (overheat) return "Перегрев";
        if (m.Load > 0 || m.Bus > 0 || m.Encoder > 0 || m.Decoder > 0 ||
            (m.Watts >= 15 && m.Core >= 800)) return "Активна";
        return m.Load == 0 || (m.Events & ClockEvents.Idle) != 0 ? "Простой" : "Активна";
    }

    void DisplayMetrics(GpuMetrics m, int perf)
    {
        currentTemp = m.Temperature; currentPower = m.Watts; load = m.Load;
        int reported = ReasonMask(m.Events);
        activity = Activity(m, ((Math.Max(perf,0) | reported) & Thrm) != 0 && m.Temperature >= HotLine);
        caps = CapMask(perf, reported, activity != "Простой", limit > 0 && !refused && m.Core >= limit - 30) | (activity == "Перегрев" ? Thrm : 0);
        if (!double.IsNaN(m.TotalMiB)) total = m.TotalMiB;
        encoder = m.Encoder; decoder = m.Decoder;
        double[] sample = { m.Core, m.Memory, m.Load, m.Bus, m.UsedMiB / 1024, m.Temperature, hotSpot, m.Watts };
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
        string gib = L.T("ГиБ");
        vram = double.IsNaN(now[iVram]) || double.IsNaN(total) ? "—" : string.Format("{0:0.#} / {1:0.#} {2}", now[iVram], total/1024, gib);
        string engines = "NVENC   " + Fmt(encoder,"%") + "\nNVDEC   " + Fmt(decoder,"%");
        rowTips[iTemp] = L.T("Порог троттлинга") + "   " + Fmt(slowdown,"°C");
        rowTips[iCore] = L.T("Максимальная частота ядра") + "   " + (Sys.HasMaxClock ? Fmt(Sys.MaxClock, L.T("МГц")) : "—");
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
                restorePending = autoRestore; resumeAttempts = 0; adapter = ""; sensors.Reset();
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
