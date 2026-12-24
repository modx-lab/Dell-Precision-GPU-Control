using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using WF = System.Windows.Forms;

// NVAPI thermal sensors v2 (undocumented). Layout and sensor indices:
// https://github.com/LibreHardwareMonitor/LibreHardwareMonitor/tree/master/LibreHardwareMonitorLib
static class Thermal
{
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [DllImport("nvapi64.dll", CallingConvention = CallingConvention.Cdecl)]
    static extern IntPtr nvapi_QueryInterface(uint id);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int Simple();
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int Enumerate([Out] IntPtr[] handles, out int count);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int Bus(IntPtr handle, out uint bus);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int Sensors(IntPtr handle, [In, Out] int[] values);
    static T Function<T>(uint id) where T : class
    {
        IntPtr p = nvapi_QueryInterface(id);
        return p == IntPtr.Zero ? null : Marshal.GetDelegateForFunctionPointer(p, typeof(T)) as T;
    }

    public static double Read(string pci, bool temperature, out string memoryType)
    {
        memoryType = "—";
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
                    // NvAPI_GPU_GetRamType has the same signature as GetBusId.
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
                    if (!temperature || read == null) break;
                    int[] data = new int[2 + 8 + 32];
                    data[0] = (2 << 16) | (data.Length * sizeof(int));
                    data[1] = 3;
                    if (read(handles[i], data) != 0) break;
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

partial class Ui
{
    const string Basic = "power.draw,temperature.gpu,utilization.gpu,clocks.gr,clocks.mem";
    const string Extra = ",memory.used,memory.total,utilization.memory,utilization.encoder,utilization.decoder";
    const string Reasons = ",clocks_event_reasons.sw_power_cap,clocks_event_reasons.hw_thermal_slowdown,clocks_event_reasons.sw_thermal_slowdown,clocks_event_reasons.hw_power_brake_slowdown,clocks_event_reasons.gpu_idle,clocks_event_reasons.hw_slowdown";
    string query = Basic + Extra + Reasons;
    string ReadMetrics()
    {
        // Older drivers use clocks_throttle_reasons or lack individual fields.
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
    double hotSpot = double.NaN, slowdown = double.NaN;
    string vram = "—", activity = "Активна";
    readonly Samples powerStats = new Samples(), tempStats = new Samples();
    sealed class Samples
    {
        public double Max = double.NaN;
        double min, mean;
        long count;
        public void Add(double v)
        {
            if (double.IsNaN(v)) return;
            if (count == 0) min = Max = v;
            Max = Math.Max(v, Max);
            min = Math.Min(v, min);
            mean += (v - mean) / ++count;
        }
        public string Summary(string unit)
        {
            return L.T("Мин. / сред. / макс.") + "\n" + (count == 0 ? "—" :
                string.Format("{0:0.#} / {1:0.#} / {2:0.#} {3}", min, mean, Max, unit));
        }
    }

    string memoryType = "—", infoText = "";
    readonly string bios = Convert.ToString(Microsoft.Win32.Registry.GetValue(
        @"HKEY_LOCAL_MACHINE\HARDWARE\DESCRIPTION\System\BIOS", "BIOSVersion", "—"));
    static readonly Version CurrentVersion = new Version(Assembly.GetExecutingAssembly().GetName().Version.ToString(3));
    void ShowInfo()
    {
        string version = "Dell Precision GPU Control  ·  v" + CurrentVersion;
        F<TextBlock>("Version").Text = version;
        F<TextBlock>("InfoGpu").Text = gpu.Text;
        F<TextBlock>("InfoLaptop").Text = laptop.Text;
        string driver = Field(adapter, "KMD Version");
        int boostStatus = Sys.BoostState();
        var rows = new Dictionary<string,string> {
            { L.T("BIOS ноутбука"), bios },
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
        F<ItemsControl>("Details").ItemsSource = rows;
        infoText = string.Join(Environment.NewLine, new[] { version, laptop.Text, gpu.Text }
            .Concat(rows.Select(row => row.Key + ": " + row.Value)));
    }

    internal static string Activity(string[] f, double u)
    {
        Func<int,bool> on = i => i < f.Length && f[i].Trim() == "Active";
        if (on(11) || on(12)) return "Перегрев";
        if (on(13)) return "Ограничение питания";
        if (on(15)) return "Аппаратное ограничение";
        if (on(14) && u == 0) return "Простой";
        if (on(10)) return "Предел мощности";
        return on(14) || u == 0 ? "Простой" : "Активна";
    }

    void DisplayMetrics(string[] f, double p, double t, double c, double u)
    {
        currentTemp = t; currentPower = p; load = u;
        activity = Activity(f,u);
        powerStats.Add(p);
        tempStats.Add(t);
        Func<int,double> value = i => i < f.Length ? Num(f[i]) : double.NaN;
        if (!double.IsNaN(value(6))) total = value(6);
        vram = double.IsNaN(value(5)) || double.IsNaN(total) ? "—" :
            string.Format("{0:0.#} / {1:0.#} {2}", value(5)/1024, total/1024, L.T("ГиБ"));
        string w = L.T("Вт"), mhz = L.T("МГц");
        power.Set(p, "0.0", w, watts > 0 ? L.T("предел ") + Fmt(watts,w) : " ", watts, false);
        temp.Set(t, "0", "°C", L.T("макс. ") + Fmt(Math.Round(tempStats.Max),"°C"), 100, t >= 90);
        F<Run>("Hot").Text = " / " + (double.IsNaN(hotSpot) ? "—" : hotSpot.ToString("0") + "°");
        core.Set(c, "0", mhz, L.T("память ") + Fmt(value(4), mhz), Sys.MaxClock, false);
        use.Set(u, "0", "%", "VRAM " + vram, 100, false);
        var cards = F<UniformGrid>("Stats").Children;
        ((Border)cards[0]).ToolTip = powerStats.Summary(w);
        ((Border)cards[1]).ToolTip = "GPU / Hot Spot   " + Fmt(t,"°C") + " / " + Fmt(hotSpot,"°C") + "\n" +
            tempStats.Summary("°C") + "\n" + L.T("Порог троттлинга") + "   " + Fmt(slowdown,"°C");
        ((Border)cards[2]).ToolTip = L.T("Максимальная частота ядра") + "   " + (Sys.HasMaxClock ? Fmt(Sys.MaxClock,mhz) : "—") +
            "\n" + L.T("Ядро / видеопамять, МГц") + "   " + (limit > 0 && !refused ? limit.ToString() : "—") + " / " +
            (memoryLimit > 0 ? memoryLimit.ToString() : L.T("Авто"));
        ((Border)cards[3]).ToolTip = "VRAM   " + Fmt(value(5),L.T("МиБ")) + " / " + Fmt(total,L.T("МиБ")) +
            "\n" + L.T("Контроллер памяти") + "   " + Fmt(value(7),"%") +
            "\nNVENC   " + Fmt(value(8),"%") + "\nNVDEC   " + Fmt(value(9),"%");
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
        F<Button>("Updates").Click += async delegate { await CheckUpdates(); };
        F<Button>("Release").Click += delegate {
            try { System.Diagnostics.Process.Start("https://github.com/modx-lab/Dell-Precision-GPU-Control/releases/latest"); }
            catch (System.ComponentModel.Win32Exception e) { Say(e.Message); }
        };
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
    internal static Version LatestVersion()
    {
        // Read the public release redirect only. No download or execution.
        const string root = "https://github.com/modx-lab/Dell-Precision-GPU-Control/releases/";
        var request = (System.Net.HttpWebRequest)System.Net.WebRequest.Create(root + "latest");
        request.AllowAutoRedirect = false;
        request.Timeout = request.ReadWriteTimeout = 10000;
        request.UserAgent = "Dell-Precision-GPU-Control/" + CurrentVersion;
        using (var response = (System.Net.HttpWebResponse)request.GetResponse())
        {
            string path = response.Headers["Location"];
            Uri url;
            Version latest;
            if (string.IsNullOrEmpty(path) || !Uri.TryCreate(request.RequestUri, path, out url) ||
                !url.AbsoluteUri.StartsWith(root + "tag/", StringComparison.OrdinalIgnoreCase) ||
                !Version.TryParse(url.Segments.Last().TrimStart('v','V'), out latest))
                throw new System.Net.WebException();
            return latest;
        }
    }

    async Task CheckUpdates()
    {
        var button = F<Button>("Updates");
        var result = F<TextBlock>("UpdateStatus");
        var release = F<Button>("Release");
        button.IsEnabled = false;
        release.Visibility = Visibility.Collapsed;
        result.Text = L.T("Проверка…");
        try
        {
            var latest = await Task.Run(() => LatestVersion());
            result.Text = latest > CurrentVersion ? L.T("Доступна версия ") + latest : L.T("Обновлений нет");
            if (latest > CurrentVersion) release.Visibility = Visibility.Visible;
        }
        catch (System.Net.WebException)
        {
            result.Text = L.T("Не удалось проверить обновления");
            release.Visibility = Visibility.Visible;
        }
        finally { button.IsEnabled = true; }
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
        }));
    }
    int Profile()
    {
        var line = WF.SystemInformation.PowerStatus.PowerLineStatus;
        if (batteryMode == 0 || line == WF.PowerLineStatus.Online) return 0;
        return line == WF.PowerLineStatus.Offline ? batteryMode : activeProfile;
    }
    // Автопрофиль не перезаписывает сохранённые настройки для сети.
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
        if (target > 0) custom.Value = target;
        memory.Value = Math.Max(0,Array.IndexOf(steps,mem));
        await Apply(target,mem,true);
        applyingAutomatic = false;
        if (autoRestore && refused && !unsupported && !change && ++resumeAttempts < 3) restorePending = true;
        else resumeAttempts = 0;
    }

    [DllImport("user32.dll")] static extern bool DestroyIcon(IntPtr handle);
    System.Drawing.Icon numeric;
    string lastNumber;
    void SetTray(System.Drawing.Icon fallback)
    {
        double value = trayMode == 1 ? currentTemp : trayMode == 2 ? currentPower : load;
        if (trayMode == 0 || asleep || double.IsNaN(value)) { tray.Icon = fallback; return; }
        string label = value.ToString("0");
        if (label != lastNumber)
        {
            using (var bmp = new System.Drawing.Bitmap(32,32))
            using (var draw = System.Drawing.Graphics.FromImage(bmp))
            using (var font = new System.Drawing.Font("Segoe UI", label.Length > 2 ? 16 : 22, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel))
            using (var format = new System.Drawing.StringFormat { Alignment = System.Drawing.StringAlignment.Center, LineAlignment = System.Drawing.StringAlignment.Center })
            {
                draw.Clear(System.Drawing.Color.FromArgb(30,41,59));
                draw.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
                draw.DrawString(label,font,System.Drawing.Brushes.White,new System.Drawing.RectangleF(-3,-1,38,33),format);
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
