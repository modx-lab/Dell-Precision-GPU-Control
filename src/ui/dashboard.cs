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
    string adapterReport = "", pci = "", architecture = "—";
    string adapter
    {
        get { return adapterReport; }
        set { adapterReport = value; architecture = Field(value, "Product Architecture"); }
    }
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
    string vram = "—", activity = "Active";
    int caps;
    const int Pwr = 1, Thrm = 2, Idle = 16, Hardware = 32, Clock = 64;

    const int iCore = 0, iMemory = 1, iLoad = 2, iBus = 3, iVram = 4, iTemp = 5, iHot = 6, iPower = 7;
    static readonly string[] Formats = { "0", "0", "0", "0", "0.0", "0", "0", "0.0" };
    readonly double[] now = Enumerable.Repeat(double.NaN, 8).ToArray();
    readonly Samples[] stats = Enumerable.Range(0, 8).Select(i => new Samples()).ToArray();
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
    static readonly string[] CapNames = { "Power limit", "Thermal limit", "Reliability voltage limit", "Operating voltage limit", "Low load", "Hardware slowdown", "The clock has reached the limit you set" };
    string shownCaps;
    // Метки: зелёная норма, жёлтая внимание, красная проблема, серая простой
    internal static string CapColor(int bit, bool overheat)
    {
        return bit == Hardware || bit == Thrm && overheat ? "Alarm" : bit == Thrm ? "Warn" : bit == Idle ? "Rest" : "Good";
    }
    void ShowCaps()
    {
        int mask = asleep ? 0 : caps; bool hot = activity == "Thermal throttling";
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
        DatabaseInfo();
        F<TextBlock>("InfoLaptop").Text = laptop.Text;
        string driver = Field(adapter, "KMD Version");
        int boostStatus = Sys.BoostState();
        var system = new Dictionary<string,string> {
            { L.T("Processor"), Machine.Cpu },
            { L.T("RAM"), Fmt(Machine.Ram,L.T("GB")) },
            { "Windows", Machine.Windows },
            { L.T("Windows build"), Machine.Build },
            { "BIOS", Machine.Bios },
            { L.T("Power source"), Machine.Supply() }
        };
        var rows = new Dictionary<string,string> {
            { L.T("Architecture"), Architecture() },
            { L.T("NVIDIA driver"), driver == "—" ? Field(adapter,"Driver Version") : driver },
            { "VBIOS", Field(adapter,"VBIOS Version") },
            { "PCI", pci.Length == 0 ? "—" : pci },
            { L.T("Video memory"), Fmt(total, L.T("MiB")) },
            { L.T("VRAM type"), MemoryKind() },
            { L.T("Maximum core clock"), Sys.HasMaxClock ? Fmt(Sys.MaxClock,L.T("MHz")) : "—" },
            { L.T("Memory clocks"), steps.Length < 2 ? "—" : string.Join(" / ", steps.Skip(1)) + L.T(" MHz") },
            { L.T("Thermal slowdown"), Fmt(slowdown,"°C") },
            { L.T("Max power"), Fmt(maxPower, L.T("W")) },
            { L.T("Current power limit"), !asleep && watts > 0 ? Fmt(watts,L.T("W")) : "—" },
            { "Dynamic Boost", boostStatus < 0 ? "—" : L.T(boostStatus == 0 ? "Disabled" : "Enabled") },
            { "Hot Spot", asleep ? "—" : Fmt(hotSpot,"°C") }
        };
        if (model != null) rows.Add(L.T("Reference TGP"), Reference(model.Tgp, "W"));
        if (model != null || DriverClocks) rows.Add("Base / Boost", Reference(BaseClock,"MHz") + " / " + Reference(BoostClock,"MHz"));
        F<ItemsControl>("Machine").ItemsSource = system;
        F<ItemsControl>("Details").ItemsSource = rows;
        F<ItemsControl>("AppInfo").ItemsSource = new Dictionary<string,string> { { L.T("Version"), CurrentVersion.ToString() }, { L.T("License"), "GPL-3.0" } };
        infoText = Diagnostics(driver == "—" ? Field(adapter,"Driver Version") : driver, boostStatus);
    }

    internal static string Activity(GpuMetrics m, bool overheat)
    {
        if (overheat) return "Thermal throttling";
        if (m.Load > 0 || m.Bus > 0 || m.Encoder > 0 || m.Decoder > 0 ||
            (m.Watts >= 15 && m.Core >= 800)) return "Active";
        return m.Load == 0 || (m.Events & ClockEvents.Idle) != 0 ? "Idle" : "Active";
    }

    void DisplayMetrics(GpuMetrics m, int perf)
    {
        currentTemp = m.Temperature; currentPower = m.Watts; load = m.Load;
        int reported = ReasonMask(m.Events);
        activity = Activity(m, ((Math.Max(perf,0) | reported) & Thrm) != 0 && m.Temperature >= HotLine);
        caps = CapMask(perf, reported, activity != "Idle", limit > 0 && !refused && m.Core >= limit - 30) | (activity == "Thermal throttling" ? Thrm : 0);
        if (!double.IsNaN(m.TotalMiB)) total = m.TotalMiB;
        encoder = m.Encoder; decoder = m.Decoder;
        double[] sample = { m.Core, m.Memory, m.Load, m.Bus, m.UsedMiB / 1024, m.Temperature, hotSpot, m.Watts };
        for (int i = 0; i < sample.Length; i++) { now[i] = sample[i]; stats[i].Add(sample[i]); }
        RecordSample(sample);
        ShowStats();
    }

    void ResetStats()
    {
        for (int i = 0; i < stats.Length; i++) { stats[i].Clear(); if (Source != "—") stats[i].Add(now[i]); }
        ShowStats(); ShowTable();
    }

    void ShowStats()
    {
        string gib = L.T("GiB");
        vram = double.IsNaN(now[iVram]) || double.IsNaN(total) ? "—" : string.Format("{0:0.#} / {1:0.#} {2}", now[iVram], total/1024, gib);
        string engines = "NVENC   " + Fmt(encoder,"%") + "\nNVDEC   " + Fmt(decoder,"%");
        rowTips[iTemp] = L.T("Thermal slowdown") + "   " + Fmt(slowdown,"°C");
        rowTips[iCore] = L.T("Maximum core clock") + "   " + (Sys.HasMaxClock ? Fmt(Sys.MaxClock, L.T("MHz")) : "—");
        rowTips[iLoad] = "GPU: " + L.T("share of time the GPU was running at least one task") + "\n" + engines;
        rowTips[iBus] = L.T("VRAM bus") + ": " + L.T("share of time video memory was being read or written");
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
            try { Clipboard.SetText(infoText); button.Content = L.T("Copied"); }
            catch (ExternalException) { button.Content = L.T("Clipboard busy"); }
            await Task.Delay(1800);
            button.Content = L.T("Copy diagnostics");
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
        catch(Exception e) { Say(L.T("Failed to save the setting: ") + e.Message); }
    }
    int powerCycle;
    bool suspended;

    void OnPowerMode(object sender, Microsoft.Win32.PowerModeChangedEventArgs e)
    {
        if (win.Dispatcher.HasShutdownStarted) return;
        win.Dispatcher.BeginInvoke(new Action(delegate {
            if (closing) return;
            if (e.Mode == Microsoft.Win32.PowerModes.Suspend)
            {
                suspended = true;
                powerCycle++;
                return;
            }
            if (e.Mode == Microsoft.Win32.PowerModes.Resume)
            {
                suspended = false;
                powerCycle++;
                RecordSample(null);
                restorePending = autoRestore; resumeAttempts = 0; adapter = "";
                if (!busy) ResetSensors();
            }
            next = DateTime.Now;
            if (win.IsVisible) ShowBar();
        }));
    }
    // 0 сеть, 1–3 профиль для батареи
    int Profile()
    {
        var line = WF.SystemInformation.PowerStatus.PowerLineStatus;
        if (batteryMode == 0 || line == WF.PowerLineStatus.Online) return 0;
        return line == WF.PowerLineStatus.Offline ? batteryMode : activeProfile;
    }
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
    DateTime lastRead;
    const int TipLength = 127;

    string TrayTip(string mode, bool limitsShown)
    {
        if (!found) return gpu.Text;
        var lines = new List<string> { GpuName + " · " + State, mode };
        if (!asleep && Source != "—")
        {
            var readings = new List<string>(3);
            if (trayMode != 1 && !double.IsNaN(currentTemp)) readings.Add(Fmt(Math.Round(currentTemp),"°C"));
            if (trayMode != 2 && !double.IsNaN(currentPower)) readings.Add(Fmt(Math.Round(currentPower),L.T("W")));
            if (trayMode != 3 && !double.IsNaN(load)) readings.Add(Fmt(load,"%"));
            if (readings.Count > 0) lines.Add(string.Join(" · ", readings));

            string mhz = L.T(" MHz");
            if (!double.IsNaN(now[iCore]) && (!limitsShown || now[iCore] != limit))
                lines.Add(L.T("Core") + " " + Cell(now[iCore],iCore) + mhz);
            string memoryClock = !double.IsNaN(now[iMemory]) && (!limitsShown || memoryLimit <= 0 || now[iMemory] != memoryLimit)
                ? Cell(now[iMemory],iMemory) + mhz : "";
            if (memoryClock.Length > 0 || vram != "—")
                lines.Add("VRAM " + memoryClock + (vram == "—" ? "" : (memoryClock.Length > 0 ? " · " : "") + vram));
        }
        while (lines.Count > 1 && string.Join("\n",lines).Length > TipLength) lines.RemoveAt(lines.Count - 1);
        return string.Join("\n",lines);
    }

    // NotifyIcon.Text принимает 63 знака, Windows показывает 127
    const BindingFlags TrayFlags = BindingFlags.NonPublic | BindingFlags.Instance;
    static readonly FieldInfo TrayText = typeof(WF.NotifyIcon).GetField("text", TrayFlags);
    static readonly MethodInfo UpdateIcon = typeof(WF.NotifyIcon).GetMethod("UpdateIcon", TrayFlags);

    void SetTrayTip(string tip)
    {
        if (tray.Text == tip) return;
        if (tip.Length <= 63 || TrayText == null || UpdateIcon == null)
        {
            tray.Text = tip.Length > 63 ? tip.Substring(0, 63) : tip;
            return;
        }
        TrayText.SetValue(tray, tip);
        if (tray.Visible) UpdateIcon.Invoke(tray,new object[] { true });
    }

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
