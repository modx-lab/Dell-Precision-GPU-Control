using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;
using WF = System.Windows.Forms;

// Карточка показателя
class Stat
{
    readonly Run val, unit; readonly TextBlock sub; readonly ProgressBar bar;
    public Stat(Window w, int i) { val = (Run)w.FindName("V" + i); unit = (Run)w.FindName("U" + i); sub = (TextBlock)w.FindName("S" + i); bar = (ProgressBar)w.FindName("P" + i); }
    public void Set(double v, string format, string u, string note, double max, bool bad)
    {
        val.Text = double.IsNaN(v) ? "—" : v.ToString(format); unit.Text = double.IsNaN(v) ? "" : "\u00A0" + u; sub.Text = note;
        bar.Maximum = max > 0 ? max : 100; bar.Value = double.IsNaN(v) ? 0 : Math.Min(v, bar.Maximum);
        bar.SetResourceReference(Control.ForegroundProperty, bad ? "Bad" : "Pri");
    }
}

partial class Ui
{
    readonly List<Action> texts = new List<Action>();
    bool found, compact;
    int theme;
    // Цвета тем
    static readonly string[] Keys = { "Bg", "Fg", "Card", "Line", "Dim", "Muted", "Pri", "PriFg", "Off", "TabOn", "TabLine", "Bad" };
    static readonly string[] DarkSet = { "#020618", "#F8FAFC", "#040A17", "#1B2030", "#90A1B9", "#1D293D", "#E2E8F0", "#0F172B", "#45556C", "#0B1224", "#3A475C", "#FF6467" };
    static readonly string[] GraySet = { "#F0F0F0", "#000000", "#F0F0F0", "#DCDCDC", "#555555", "#E1E1E1", "#111111", "#FFFFFF", "#777777", "#FFFFFF", "#0078D7", "#B80000" };
    static readonly string[] LightSet = { "#FFFFFF", "#020618", "#FFFFFF", "#E2E8F0", "#62748E", "#F1F5F9", "#0F172B", "#F8FAFC", "#A9B5C6", "#FFFFFF", "#E2E8F0", "#E7000B" };

    // WindowsTheme: «как в Windows» до версии 1.0.7
    const int DarkTheme = 0, LightTheme = 1, WindowsTheme = 2, ClassicTheme = 3;
    bool Classic { get { return theme == ClassicTheme; } }
    static int SavedTheme()
    {
        int t = Sys.Read("Theme", DarkTheme);
        if (t != WindowsTheme) return t == LightTheme || t == ClassicTheme ? t : DarkTheme;
        object v = Microsoft.Win32.Registry.GetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize", "AppsUseLightTheme", 1);
        t = v is int && (int)v == 0 ? DarkTheme : LightTheme;
        try { Sys.Write("Theme", t); } catch (Exception) { }
        return t;
    }

    void SetTheme(int t)
    {
        bool light = t != DarkTheme, form = (t == ClassicTheme) != Classic;
        theme = t;
        string[] set = Classic ? GraySet : light ? LightSet : DarkSet;
        win.Resources["Accent"] = new SolidColorBrush(Classic ? Color.FromRgb(0,103,192) : light ? Color.FromRgb(29,78,216) : Color.FromRgb(147,197,253));
        for (int i = 0; i < Keys.Length; i++) win.Resources[Keys[i]] = new SolidColorBrush((Color)ColorConverter.ConvertFromString(set[i]));
        IntPtr h = new WindowInteropHelper(win).Handle;
        int on = light ? 0 : 1;
        if (h != IntPtr.Zero)
        {
            HwndSource.FromHwnd(h).CompositionTarget.BackgroundColor = ((SolidColorBrush)win.Resources["Bg"]).Color;
            DwmSetWindowAttribute(h, 20, ref on, 4);
            // Перерисовка заголовка в Windows 10
            IntPtr a = new IntPtr(win.IsActive ? 1 : 0), b = new IntPtr(win.IsActive ? 0 : 1);
            SendMessage(h, 0x86, b, IntPtr.Zero); SendMessage(h, 0x86, a, IntPtr.Zero);
        }
        if (!form) return;
        Pages();
        if (win.WindowState == WindowState.Maximized) Fit(true); else Resize();
    }

    string page;
    // null: главная
    void ShowPage(string name)
    {
        string from = page;
        page = name;
        Pages();
        if (name == null) Fit(true);
        F<ScrollViewer>("Scroll").ScrollToTop();
        F<Button>(Classic ? name == "Page" ? "cBack" : name == "InfoPage" ? "cBackInfo" : from == "InfoPage" ? "cInfoBtn" : "cGear" :
            name == "Page" ? "Back" : name == "InfoPage" ? "BackInfo" : name == "ProcPage" ? "Back2" : from == "ProcPage" ? "ProcCard" : from == "InfoPage" ? "Info" : "Gear").Focus();
    }

    static Visibility Show(bool on) { return on ? Visibility.Visible : Visibility.Collapsed; }
    void Pages()
    {
        if (Classic && page == "ProcPage") page = null;
        F<Grid>("Classic").Visibility = F<Border>("cBar").Visibility = Show(Classic);
        F<Grid>("cMain").Visibility = Show(page == null); F<Grid>("cPage").Visibility = Show(page == "Page"); F<Grid>("cInfo").Visibility = Show(page == "InfoPage");
        F<StackPanel>("Main").Visibility = Show(!Classic && page == null);
        foreach (string p in new[] { "Page", "ProcPage", "InfoPage" }) F<Border>(p).Visibility = Show(!Classic && page == p);
        win.Title = Classic && page != null ? L.T(page == "Page" ? "Настройки" : "О программе") : "Dell Precision GPU Control " + CurrentVersion;
    }

    // Раскладки: 0 обычная, 1 широкая, 2 узкая
    static readonly double[] ModernWidths = { 600, 760, 400 }, ClassicWidths = { 618, 1e9, 418 };
    double[] Widths { get { return Classic ? ClassicWidths : ModernWidths; } }
    FrameworkElement Home { get { return Classic ? (FrameworkElement)F<Grid>("cMain") : F<StackPanel>("Main"); } }
    readonly double[] heights = new double[3];
    WindowState last = WindowState.Normal;

    void Form(int n)
    {
        if (Classic) { ClassicForm(n == 2); return; }
        bool wide = n == 1;
        foreach (string name in new[] { "BatteryTabs", "UpdateButtons" })
        {
            DockPanel.SetDock(F<FrameworkElement>(name), n == 2 ? Dock.Bottom : Dock.Right);
            F<FrameworkElement>(name).Margin = n == 2 ? new Thickness(0, 7, 0, 0) : new Thickness(14, 0, 0, 0);
        }
        foreach (string name in new[] { "En", "Ru", "Uk", "Tray0", "Tray1", "Tray2", "Tray3", "Battery0", "Battery1", "Battery2", "Battery3" })
            F<RadioButton>(name).Padding = n == 2 ? new Thickness(7, 4, 7, 4) : new Thickness(11, 4, 11, 4);
        F<Grid>("InfoCards").ColumnDefinitions[1].Width = new GridLength(n == 2 ? 0 : 6, GridUnitType.Star);
        Border info = F<Border>("InfoCard");
        Grid.SetRow(info, n == 2 ? 1 : 0); Grid.SetColumn(info, n == 2 ? 0 : 1);
        info.Margin = n == 2 ? new Thickness(0, 10, 0, 0) : new Thickness(10, 0, 0, 0);
        laptop.FontSize = n == 2 ? 18 : 20;
        F<UniformGrid>("Stats").Columns = n == 2 ? 2 : 4;
        F<Grid>("Cards").ColumnDefinitions[1].Width = new GridLength(wide ? 1 : 0, GridUnitType.Star);
        Grid side = F<Grid>("Side");
        Grid.SetRow(side, wide ? 0 : 1); Grid.SetColumn(side, wide ? 1 : 0);
        side.Margin = wide ? new Thickness(10, 0, 0, 0) : new Thickness(0, 10, 0, 0);
        F<Border>("PowerCard").Padding = new Thickness(16, wide ? 13 : 11, 16, 10);
    }

    void Heights()
    {
        FrameworkElement main = Home;
        for (int i = 0; i < 3; i++)
        {
            if (Classic && i == 1) { heights[i] = double.PositiveInfinity; continue; }
            Form(i); main.Measure(new Size(Widths[i], double.PositiveInfinity)); heights[i] = main.DesiredSize.Height + (Classic ? F<Border>("cBar").Height : 0);
        }
    }

    // Размер окна по высоте главной
    void Resize()
    {
        double width = (compact ? 420 : 620) + (Classic ? 16 : 0);
        if (win.SizeToContent != SizeToContent.Manual) { win.Width = width; Form(compact ? 2 : 0); return; }
        win.WindowState = WindowState.Normal;
        FrameworkElement main = Home; Visibility was = main.Visibility;
        main.Visibility = Visibility.Visible; Heights(); main.Visibility = was;
        IntPtr h = new WindowInteropHelper(win).Handle;
        double k = HwndSource.FromHwnd(h).CompositionTarget.TransformFromDevice.M11;
        System.Drawing.Rectangle a = WF.Screen.FromHandle(h).WorkingArea;
        double chrome = win.ActualHeight - F<DockPanel>("Shell").ActualHeight;
        win.Width = width; win.Height = Math.Min(a.Height * k, Math.Ceiling(chrome + heights[compact ? 2 : 0]));
        { win.Left = Math.Max(a.Left * k, Math.Min(win.Left, a.Right * k - win.Width)); win.Top = Math.Max(a.Top * k, Math.Min(win.Top, a.Bottom * k - win.Height)); }
        Fit(false);
    }

    // Раскладка и масштаб под размер окна
    void Fit(bool measure)
    {
        ScrollViewer view = F<ScrollViewer>("Scroll"); FrameworkElement main = Home; Grid root = F<Grid>("Root");
        double w = view.ActualWidth, h = F<DockPanel>("Shell").ActualHeight;
        if (win.SizeToContent != SizeToContent.Manual || w < 1 || h < 1) return;
        if (measure && main.Visibility == Visibility.Visible) Heights();
        int best = 2; double scale = 0;
        for (int i = compact ? 2 : 0; i < 3; i++)
        {
            double s = Math.Min(2, Math.Min(w / Widths[i], h / heights[i]));
            if (w >= Widths[i] * 0.85 && s > scale + 0.01) { best = i; scale = s; }
        }
        scale = scale > 0.999 && scale < 1.02 ? 1 : Math.Max(0.85, scale);
        Form(best);
        root.LayoutTransform = F<Border>("cBar").LayoutTransform = new ScaleTransform(scale, scale);
        root.InvalidateMeasure();
    }
    [DllImport("user32.dll")] static extern IntPtr SendMessage(IntPtr h, int m, IntPtr w, IntPtr l);
    [DllImport("dwmapi.dll")] static extern int DwmSetWindowAttribute(IntPtr h, int a, ref int v, int n);

    readonly Window win;
    readonly TextBlock state, laptop, gpu, boostText, autoText, noteText;
    readonly RadioButton quiet, mid, full;
    readonly Slider custom;
    readonly CheckBox boost, auto;
    readonly Border note, customCard;
    readonly StackPanel controls;
    readonly Stat power, temp, core, use;
    readonly DispatcherTimer timer = new DispatcherTimer();
    readonly WF.NotifyIcon tray = new WF.NotifyIcon();
    readonly WF.ToolStripItem mQuiet, mMid;
    readonly System.Drawing.Icon iconOn = Tray("on.ico"), iconOff = Tray("off.ico"), iconOnSleep = Tray("on-sleep.ico"), iconOffSleep = Tray("off-sleep.ico");
    // Выполняется команда
    bool working, boosting, starting;
    int queued = -1, queuedMemory, memoryLimit, presetMemory;
    int[] steps = { 0 };
    Slider memory;
    bool busy, ready, refused, unsupported, asleep;
    bool syncing, picked;
    int lastClock, lastMemory;
    DateTime next;
    List<Proc> programs = new List<Proc>();
    // Сортировка процессов, см. Proc.Sorted
    int order = 7;
    int limit, requested, above, awake, fQuiet = 1000, fMid = 1200;
    double clock, watts, pause;
    double currentMemory = double.NaN;

    T F<T>(string n) where T : class { return (T)win.FindName(n); }

    public Ui(bool hidden)
    {
        using (Stream s = Assembly.GetExecutingAssembly().GetManifestResourceStream("ui.xaml")) win = (Window)XamlReader.Load(s);
        // Шрифт Inter из ресурсов программы
        Uri pack = new Uri("pack://application:,,,/");
        win.Resources["Sans"] = new FontFamily(pack, "./fonts/#Inter, Segoe UI");
        win.Resources["Display"] = new FontFamily(pack, "./fonts/#Inter Display, ./fonts/#Inter, Segoe UI");
        state = F<TextBlock>("State"); laptop = F<TextBlock>("Laptop"); gpu = F<TextBlock>("Gpu");
        boostText = F<TextBlock>("BoostText"); autoText = F<TextBlock>("AutoText"); noteText = F<TextBlock>("NoteText");
        quiet = F<RadioButton>("Quiet"); mid = F<RadioButton>("Mid"); full = F<RadioButton>("Full"); custom = F<Slider>("Custom");
        memory = F<Slider>("Memory");
        boost = F<CheckBox>("Boost"); auto = F<CheckBox>("Auto"); note = F<Border>("Note"); customCard = F<Border>("CustomCard"); controls = F<StackPanel>("Controls");
        power = new Stat(win, 0); temp = new Stat(win, 1); core = new Stat(win, 2); use = new Stat(win, 3);
        Collect(win);
        RadioButton[] lang = { F<RadioButton>("Ru"), F<RadioButton>("Uk"), F<RadioButton>("En") };
        for (int i = 0; i < 3; i++)
        {
            int n = i;
            lang[i].IsChecked = i == L.Cur;
            lang[i].Click += delegate { L.Cur = n; Relabel(); try { Sys.Write("Language", n); } catch (Exception e) { Say(L.T("Не удалось сохранить параметр: ") + e.Message); } };
        }
        win.Icon = BitmapFrame.Create(Res("app.ico"), BitmapCreateOptions.None, BitmapCacheOption.OnLoad);
        win.MaxHeight = SystemParameters.WorkArea.Height;

        win.SourceInitialized += delegate { SetTheme(theme); };
        SetTheme(SavedTheme());
        Pages();
        var themes = new Dictionary<string, int> { { "Dark", DarkTheme }, { "Light", LightTheme }, { "Gray", ClassicTheme } };
        foreach (var item in themes)
        {
            int n = item.Value; RadioButton choice = F<RadioButton>(item.Key);
            choice.IsChecked = n == theme;
            choice.Click += delegate { SetTheme(n); UpdateStatus(); if (Classic) F<RadioButton>("cGray").Focus(); else choice.Focus(); try { Sys.Write("Theme", n); } catch (Exception e) { Say(L.T("Не удалось сохранить параметр: ") + e.Message); } };
        }
        CheckBox small = F<CheckBox>("Compact");
        small.IsChecked = compact = Sys.Read("Compact", 0) == 1;
        Resize();
        small.Click += delegate { compact = small.IsChecked == true; Resize(); try { Sys.Write("Compact", compact ? 1 : 0); } catch (Exception e) { Say(L.T("Не удалось сохранить параметр: ") + e.Message); } };
        Options();
        SetupClassic();
        F<Button>("Info").Click += delegate { ShowInfo(); ShowPage("InfoPage"); };
        F<Button>("BackInfo").Click += delegate { ShowPage(null); };
        F<Button>("Gear").Click += delegate { ShowPage("Page"); };
        F<Button>("ProcCard").Click += delegate { ShowPage("ProcPage"); };
        F<Button>("Back").Click += delegate { ShowPage(null); };
        F<Button>("Back2").Click += delegate { ShowPage(null); };
        order = Math.Max(0, Math.Min(7, Sys.Read("ProcessSort", 7)));
        for (int i = 0; i < 4; i++)
        {
            int n = i;
            F<Button>("Sort" + i).Click += delegate
            {
                // Сначала имя и PID по возрастанию, числа по убыванию
                order = order / 2 == n ? order ^ 1 : n * 2 + n / 2;
                ShowOrder(); ShowPrograms(programs, true); SaveOption("ProcessSort", order);
            };
        }
        F<ItemsControl>("ProcList").MouseLeave += delegate { ShowPrograms(programs); };
        F<ScrollViewer>("cProcScroll").MouseLeave += delegate { ShowPrograms(programs); };
        ShowOrder();
        win.PreviewKeyDown += delegate(object o, KeyEventArgs e) { if (e.Key == Key.Escape && page != null) { ShowPage(null); e.Handled = true; } };
        win.StateChanged += delegate { if (win.WindowState == WindowState.Minimized) { win.Hide(); Slow(true); } else last = win.WindowState; };
        // Дальше содержимое подстраивается под окно
        win.ContentRendered += delegate { win.SizeToContent = SizeToContent.Manual; win.MaxHeight = double.PositiveInfinity; Fit(true); };
        F<ScrollViewer>("Scroll").SizeChanged += delegate { Fit(false); };
        F<StackPanel>("Main").SizeChanged += delegate(object o, SizeChangedEventArgs e) { if (e.HeightChanged) Fit(true); };
        F<Grid>("cMain").SizeChanged += delegate(object o, SizeChangedEventArgs e) { if (e.HeightChanged) Fit(true); };
        win.Closed += delegate { Quit(); };
        quiet.Click += delegate { SetLimit(fQuiet); };
        mid.Click += delegate { SetLimit(fMid); };
        full.Click += delegate { SetLimit(0); };
        settle.Tick += delegate { Commit(); };
        foreach (string name in new[] { "Custom", "Memory", "cCustom", "cMemory" }) F<Slider>(name).KeyDown += delegate(object o, KeyEventArgs e) { if (e.Key == Key.Enter) Commit(); };
        Arrows(custom, 25, "Core", "cCore"); Arrows(memory, 1, "Mem", "cMem");
        memory.ValueChanged += delegate { Pick(); };
        custom.ValueChanged += delegate { Pick(); };
        F<Button>("Retry").Click += async delegate { await Apply(lastClock, lastMemory); };
        F<Button>("Reset").Click += delegate { ResetStats(); };
        boost.Click += async delegate { if (boosting) boost.IsChecked = boost.IsChecked != true; else await SetBoost(boost.IsChecked == true); };
        auto.Click += async delegate { if (starting) auto.IsChecked = auto.IsChecked != true; else await SetAuto(auto.IsChecked == true); };

        WF.ContextMenuStrip m = new WF.ContextMenuStrip();
        WF.ToolStripItem mOpen = m.Items.Add("", null, delegate { Open(); });
        m.Items.Add(new WF.ToolStripSeparator());
        mQuiet = m.Items.Add("", null, delegate { SetLimit(fQuiet); });
        mMid = m.Items.Add("", null, delegate { SetLimit(fMid); });
        WF.ToolStripItem mFull = m.Items.Add("", null, delegate { SetLimit(0); });
        m.Items.Add(new WF.ToolStripSeparator());
        WF.ToolStripItem mExit = m.Items.Add("", null, delegate { Quit(); });
        texts.Add(delegate { mOpen.Text = L.T("Открыть"); mFull.Text = L.T("Стандартный, без ограничений"); mExit.Text = L.T("Выход"); });
        tray.ContextMenuStrip = m;
        tray.MouseClick += delegate(object s, WF.MouseEventArgs e) { if (e.Button == WF.MouseButtons.Left) Open(); };

        timer.Tick += async delegate { await Tick(); };
        Slow(hidden);
        controls.IsEnabled = false;
        Relabel();
        tray.Visible = true;
        StartUpdateChecks();
        if (!hidden) win.Show();
        win.Dispatcher.BeginInvoke(new Action(Init));
    }

    // Подписи разметки, у которых есть перевод
    void Collect(DependencyObject o)
    {
        TextBlock b = o as TextBlock; Run r = o as Run; Button u = o as Button;
        if (b != null && b.Inlines.Count == 1 && L.Has(b.Text)) { string k = b.Text; texts.Add(delegate { b.Text = L.T(k); }); return; }
        if (r != null && L.Has(r.Text)) { string k = r.Text; texts.Add(delegate { r.Text = L.T(k); }); }
        if (u != null && L.Has(u.Content as string)) { string k = (string)u.Content; texts.Add(delegate { u.Content = L.T(k); }); }
        ToggleButton q = o as ToggleButton;
        if (q != null && L.Has(q.Content as string)) { string k = (string)q.Content; texts.Add(delegate { q.Content = L.T(k); }); }
        HeaderedContentControl h = o as HeaderedContentControl;
        if (h != null && L.Has(h.Header as string)) { string k = (string)h.Header; texts.Add(delegate { h.Header = L.T(k); }); }
        string a = System.Windows.Automation.AutomationProperties.GetName(o);
        if (L.Has(a)) texts.Add(delegate { System.Windows.Automation.AutomationProperties.SetName(o, L.T(a)); });
        foreach (object c in LogicalTreeHelper.GetChildren(o)) if (c is DependencyObject) Collect((DependencyObject)c);
    }

    bool Free { get { return limit == 0 && memoryLimit == 0 && !refused; } }
    // Значения над ползунками
    void ShowValues()
    {
        int mem = steps[(int)memory.Value]; bool number = controls.IsEnabled && (!Free || picked || working);
        string mhz = !controls.IsEnabled ? "—" : number ? custom.Value.ToString("0") : L.T("без предела"), vram = !controls.IsEnabled ? "—" : mem == 0 ? L.T("Авто") : mem.ToString();
        F<Run>("CustomNum").Text = F<TextBlock>("cCore").Text = mhz; F<Run>("CustomUnit").Text = number ? L.T(" МГц") : "";
        F<Run>("MemoryNum").Text = F<TextBlock>("cMem").Text = vram; F<Run>("MemoryUnit").Text = controls.IsEnabled && mem > 0 ? L.T(" МГц") : "";
    }

    void Arrows(Slider slider, int step, params string[] names)
    {
        foreach (string name in names)
        {
            F<RepeatButton>(name + "Dn").Click += delegate { slider.Value -= step; };
            F<RepeatButton>(name + "Up").Click += delegate { slider.Value += step; };
        }
    }

    // Ползунок сдвинул пользователь
    void Pick()
    {
        ShowValues();
        if (syncing) return;
        picked = true;
        ShowLimits();
        Settle();
    }

    // Ползунок сдвинула программа
    void SetSliders(int mhz, int mem)
    {
        syncing = true;
        if (mhz > 0) custom.Value = mhz;
        memory.Value = Math.Max(0, Array.IndexOf(steps, mem));
        syncing = picked = false;
    }

    void Relabel()
    {
        foreach (Action a in texts) a();
        DisplayUpdate();
        F<Button>("Info").ToolTip = L.T("О программе");
        F<Button>("Reset").ToolTip = L.T("Сбросить мин., сред. и макс.");
        Pages();
        F<TextBlock>("QuietText").Text = L.T("до ") + fQuiet + L.T(" МГц"); F<TextBlock>("MidText").Text = L.T("до ") + fMid + L.T(" МГц");
        mQuiet.Text = L.T("Тихий, до ") + fQuiet + L.T(" МГц"); mMid.Text = L.T("Средний, до ") + fMid + L.T(" МГц");
        if (steps.Length > 1)
        {
            F<TextBlock>("ClockTitle").Text = L.T("Ядро и видеопамять");
            F<TextBlock>("ClockHint").Text = L.T("Ядро / видеопамять, МГц");
            string value = presetMemory == 0 ? L.T("Авто") : presetMemory.ToString();
            F<TextBlock>("QuietText").Text = fQuiet + " / " + value;
            F<TextBlock>("MidText").Text = fMid + " / " + value;
            string suffix = " · VRAM " + value + (presetMemory == 0 ? "" : L.T(" МГц"));
            mQuiet.Text += suffix;
            mMid.Text += suffix;
        }
        F<TextBlock>("AutoSize").Text = L.T("В области уведомлений, с пределом частоты ") + "0000" + L.T(" МГц");
        if (Sys.Laptop.Length > 0) { laptop.Text = Sys.Laptop; gpu.Text = found ? Sys.Gpu : L.T("Видеокарта NVIDIA не обнаружена"); }
        UpdateBoost(); ShowStats(); UpdateStatus(); ShowPrograms(programs); Fit(true);
        if (ready) { var t = Poll(); }
    }

    // Поток не закрывать: его читает WPF
    static Stream Res(string n) { return Assembly.GetExecutingAssembly().GetManifestResourceStream(n); }
    static System.Drawing.Icon Tray(string n) { using (Stream s = Res(n)) return new System.Drawing.Icon(s, WF.SystemInformation.SmallIconSize); }
    void Slow(bool on) { timer.Interval = TimeSpan.FromSeconds(on ? 5 : 1); }
    void Quit()
    {
        updateTimer.Stop();
        timer.Stop();
        Microsoft.Win32.SystemEvents.PowerModeChanged -= OnPowerMode;
        tray.Visible = false;
        if (numeric != null) numeric.Dispose();
        Application.Current.Shutdown();
    }

    public void Open()
    {
        win.Show(); win.WindowState = last; win.Activate(); Slow(false);
        if (ready) { var t = Poll(); }
    }

    void Say(string s)
    {
        noteText.Text = F<TextBlock>("NoteText2").Text = s ?? "";
        note.Visibility = F<Border>("Note2").Visibility = string.IsNullOrEmpty(s) ? Visibility.Collapsed : Visibility.Visible;
        F<Button>("Retry").Visibility = Show(refused && !unsupported && !string.IsNullOrEmpty(s));
    }

    async void Init()
    {
        found = await Task.Run(() => { Sys.Migrate(); return Sys.Detect(); });
        // После входа в Windows драйвер готов не сразу
        for (int i = 0; i < 5 && !found; i++) { await Task.Delay(3000); found = await Task.Run(() => Sys.Detect()); }

        fQuiet = (int)Math.Round(Sys.MaxClock * 0.48 / 50) * 50;
        fMid = (int)Math.Round(Sys.MaxClock * 0.57 / 50) * 50;
        if (found) steps = await Task.Run(() => Sys.MemorySteps());
        if (steps.Length > 1)
        {
            presetMemory = Sys.PresetMemory(steps);
            memory.Maximum = steps.Length - 1;
            F<StackPanel>("MemoryRow").Visibility = Visibility.Visible;
        }
        syncing = true; custom.Maximum = Sys.MaxClock; syncing = false;
        SetSliders((fQuiet + fMid) / 2 / 25 * 25, 0);
        F<Button>("Reset").IsEnabled = found;
        Relabel();
        if (compact || (steps.Length > 1 && win.IsVisible)) Resize();
        bool want = Sys.Read("Autostart", 1) != 0;
        auto.IsChecked = want; UpdateStatus();
        if (want) await SetAuto(true);
        if (!found) { initialized = true; UpdateStatus(); Say(L.T("Убедитесь, что видеокарта включена и драйвер NVIDIA установлен, затем перезапустите программу.")); return; }

        int saved = Sys.Read("LimitMHz", 0); bool limited = saved >= 300 && saved <= Sys.MaxClock;
        int savedMemory = Sys.Read("MemoryMHz", 0);
        if (Array.IndexOf(steps, savedMemory) < 0) savedMemory = 0;
        acClock = limited ? saved : 0;
        acMemory = limited ? savedMemory : 0;
        if (Profile() != 0) { await CheckPower(); limited = false; }
        else if (limited) { SetSliders(saved, savedMemory); await Apply(saved, savedMemory); }
        controls.IsEnabled = true; UpdateStatus();
        // Windows могла включить устройство обратно
        if (Sys.Read("NoBoost", 0) == 1 && Sys.BoostState() == 1) await SetBoost(true);
        await Poll();
        initialized = ready = true; timer.Start();
        for (int i = 0; i < 4 && limited && refused && !unsupported; i++) { await Task.Delay(5000); if (!installing && requested == 0 && refused) await Apply(saved, savedMemory); }
    }

    // Предел применяется сам, когда ползунок или стрелку отпустили
    readonly DispatcherTimer settle = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(600) };
    void Settle() { settle.Stop(); settle.Start(); }
    async void Commit()
    {
        if (working || Mouse.Captured != null) return;
        settle.Stop();
        int mhz = (int)custom.Value, mem = steps[(int)memory.Value];
        if (!picked || !refused && mhz == requested && mem == memoryLimit) return;
        picked = false;
        await Apply(mhz, mem);
    }

    public async void SetLimit(int mhz)
    {
        int mem = mhz == fQuiet || mhz == fMid ? presetMemory : 0;
        SetSliders(mhz, mem);
        await Apply(mhz, mem);
    }

    // Команда ненадолго будит карту
    void Hold(bool on) { if (asleep) next = on ? DateTime.MaxValue : DateTime.Now.AddSeconds(5); }

    // Отправка пределов драйверу
    async Task Apply(int mhz, int mem, bool automatic = false)
    {
        if (working) { queued = mhz; queuedMemory = mem; return; }
        if (!automatic) { restorePending = false; resumeAttempts = 0; }
        working = true; Hold(true); tray.ContextMenuStrip.Enabled = false;
        lastClock = mhz; lastMemory = mem;
        int applied = 0;
        bool success = false;
        string r = await Task.Run(() => Sys.SetClock(mhz, out applied, out success));
        string l = r.ToLowerInvariant();
        unsupported = l.Contains("not supported");
        refused = !success || unsupported || l.Contains("insufficient") || l.Contains("unable") || l.Contains("failed") || l.Contains("invalid");
        above = 0;
        if (!refused) { requested = mhz; limit = applied; }
        else if (mhz > 0) limit = mhz;
        string msg = unsupported ? L.T("Ограничение частоты не поддерживается этой видеокартой.") : refused ? L.T("Команда отклонена драйвером: ") + r.Replace("\r\n", " ") : null;
        bool coreOk = !refused;
        bool memoryOk = false;
        if (steps.Length > 1 && (coreOk || mhz == 0) && (mem > 0 || memoryLimit > 0 || mhz == 0))
        {
            string error = "";
            if (await Task.Run(() => Sys.SetMemory(steps[1], mem, out error)))
            {
                memoryLimit = mem;
                memoryOk = true;
            }
            else
            {
                msg = (msg == null ? "" : msg + " ") + L.T("Не удалось изменить предел видеопамяти. ") + error;
                if (mem == 0) refused = true;
                if (queued < 0) SetSliders(0, memoryLimit);
            }
        }
        try
        {
            if (!automatic && activeProfile == 0)
            {
                if (coreOk) { acClock = mhz; Sys.Write("LimitMHz", mhz); }
                if (memoryOk || (coreOk && mem == 0)) { acMemory = memoryLimit; Sys.Write("MemoryMHz", memoryLimit); }
            }
        }
        catch (Exception e) { msg = L.T("Не удалось сохранить параметр: ") + e.Message; }
        Say(msg);
        working = false; Hold(false); tray.ContextMenuStrip.Enabled = true;
        if (queued >= 0) { int q = queued; queued = -1; await Apply(q, queuedMemory); return; }
        UpdateStatus();
    }

    // Предел и профиль
    void ShowLimits()
    {
        bool ok = limit > 0 && !refused && above < 3, broken = !ok && (limit > 0 || refused), free = Free;
        bool isQuiet = ok && requested == fQuiet && memoryLimit == presetMemory;
        bool isMid = ok && requested == fMid && memoryLimit == presetMemory;
        bool manual = ok && !isQuiet && !isMid;
        string at = limit + (memoryLimit > 0 ? " / " + memoryLimit : "") + L.T(" МГц");
        state.ToolTip = ok ? L.T("Ограничение применено драйвером") : refused ? L.T("Ограничение отклонено драйвером") :
            limit > 0 ? L.T("Установлен предел ") + limit + L.T(" МГц, фактическая частота ядра ") + clock.ToString("0") + L.T(" МГц") : L.T("Ограничение частоты не установлено");
        if (memoryLimit > 0) state.ToolTip += "\nVRAM: " + memoryLimit + L.T(" МГц");
        F<Border>("Presets").ToolTip = F<TextBlock>("cLimit").ToolTip = state.ToolTip;
        F<TextBlock>("cLimit").Text = !found ? L.T(initialized ? "Видеокарта NVIDIA не обнаружена" : "Определение модели…") : ok ? L.T("Предел ") + at : L.T(broken ? "Предел не действует" : "Без ограничений");
        F<TextBlock>("cLimit").SetResourceReference(TextBlock.ForegroundProperty, broken || !found && initialized ? "Bad" : "Fg");
        customCard.SetResourceReference(Border.BorderBrushProperty, manual ? "Accent" : "Line");
        ShowValues();
        if (working || !controls.IsEnabled) return;

        state.Text = broken ? L.T("Не действует") : manual ? L.T("Вручную") + " · " + at : L.T("Предел ") + at;
        state.Visibility = Show(broken || manual || ok && requested != limit);
        state.SetResourceReference(TextBlock.ForegroundProperty, broken ? "Bad" : "Accent");
        F<RadioButton>("cHand").Tag = picked || manual ? custom.Value.ToString("0") : L.T("свой предел");
        quiet.IsChecked = isQuiet; mid.IsChecked = isMid; full.IsChecked = free;
        F<RadioButton>(picked || broken || manual || !isQuiet && !isMid && !free ? "cHand" : isQuiet ? "cQuiet" : isMid ? "cMid" : "cFull").IsChecked = true;
    }

    void UpdateStatus()
    {
        ShowLimits(); ShowBar();
        bool ok = limit > 0 && !refused && above < 3;
        bool broken = !ok && (limit > 0 || refused);
        F<StackPanel>("Power").Visibility = Show(found);
        F<TextBlock>("PowerIco").Text = asleep ? "\uE708" : "\uEA3B"; F<TextBlock>("PowerIco").FontSize = asleep ? 11 : 7;
        string status = asleep ? "Режим ожидания" : activity;
        bool hot = status == "Перегрев", rest = asleep || status == "Простой";
        F<TextBlock>("PowerText").Text = L.T(hot ? "Активна" : status);
        F<TextBlock>("PowerCap").Text = rest || (caps & ~Idle) == 0 ? "" : " · " + CapText(caps & ~Idle);
        F<TextBlock>("PowerCap").ToolTip = F<TextBlock>("cCaps").ToolTip = CapTip();
        foreach (string name in new[] { "PowerIco", "PowerText", "PowerCap" })
            F<TextBlock>(name).SetResourceReference(TextBlock.ForegroundProperty, hot ? "Bad" : rest || name == "PowerCap" ? "Dim" : "Fg");
        if (!hot && !rest) F<TextBlock>("PowerIco").Foreground = Brushes.MediumSeaGreen;
        F<TextBlock>("cCaps").Text = CapText(caps);
        TextBlock line = F<TextBlock>("cState");
        line.Text = found ? L.T(hot ? "Активна · перегрев" : status) : " ";
        if (hot || rest) line.SetResourceReference(TextBlock.ForegroundProperty, hot ? "Bad" : "Dim"); else line.Foreground = Brushes.Green;
        if (page == "InfoPage") ShowInfo();
        F<UniformGrid>("Stats").Visibility = asleep ? Visibility.Hidden : Visibility.Visible;
        F<Border>("Sleep").Visibility = Show(asleep);
        ShowTable();
        SetTray(asleep ? ok ? iconOnSleep : iconOffSleep : ok ? iconOn : iconOff);
        bool isQuiet = requested == fQuiet && memoryLimit == presetMemory;
        bool isMid = requested == fMid && memoryLimit == presetMemory;
        string mode = broken ? L.T("Не действует") : !ok ? L.T("Стандартный") :
            isQuiet ? L.T("Тихий") : isMid ? L.T("Средний") : limit + L.T(" МГц");
        string tip = asleep || !found ? "GPU · " + mode + "\n" + (asleep ? L.T(status) : gpu.Text) :
            mode + " · " + Fmt(Math.Round(currentTemp),"°C") + " · " + Fmt(Math.Round(currentPower),L.T("Вт")) +
            "\n" + Fmt(clock,L.T("МГц")) + " / " + Fmt(currentMemory,L.T("МГц")) +
            "\n" + Fmt(load,"%") + " · " + vram;
        tray.Text = tip.Length > 63 ? tip.Substring(0,63) : tip;
        autoText.Text = auto.IsChecked != true ? L.T("Отключено. После перезагрузки ограничение не сохраняется") :
            limit > 0 && !refused ? L.T("В области уведомлений, с пределом частоты ") + limit + L.T(" МГц") : L.T("В области уведомлений");
    }

    void UpdateBoost()
    {
        int st = Sys.BoostState();
        boost.IsChecked = st == 0; boost.IsEnabled = st >= 0;
        boostText.Text = st < 0 ? L.T("Функция Dynamic Boost не обнаружена") :
            st == 0 ? L.T("Функция Dynamic Boost отключена") : L.T("Отключает функцию Dynamic Boost, повышающую предел мощности видеокарты");
        F<TextBlock>("cBoost").Text = L.T(st < 0 ? "Dynamic Boost не обнаружен" : st == 0 ? "Dynamic Boost отключён" : "Dynamic Boost включён");
    }

    async Task SetBoost(bool disable)
    {
        boosting = true; Hold(true);
        boostText.Text = F<TextBlock>("cBoost").Text = disable ? L.T("Отключение Dynamic Boost…") : L.T("Включение Dynamic Boost…");
        string err = await Task.Run(() => Sys.SetBoost(!disable));
        if (err == null) try { Sys.Write("NoBoost", disable ? 1 : 0); } catch (Exception e) { err = e.Message; }
        boosting = false; Hold(false);
        UpdateBoost();
        Say(err == null ? null : "Dynamic Boost: " + err);
        await Task.Delay(1500);
        if (!asleep) await Poll();
    }

    async Task SetAuto(bool on)
    {
        starting = true;
        string err = await Task.Run(() => Sys.SetAutostart(on));
        starting = false;
        if (err != null) { auto.IsChecked = !on; Say(L.T("Не удалось настроить автозапуск: ") + err); }
        UpdateStatus();
    }

    static double Num(string s)
    {
        double d;
        return double.TryParse(s.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out d) ? d : double.NaN;
    }
    static string Fmt(double d, string unit) { return double.IsNaN(d) ? "—" : d.ToString("0.#") + "\u00A0" + unit; }

    // Проверка сна карту не будит, опрос датчиков будит
    async Task Tick()
    {
        ShowBar();
        // Два одинаковых ответа подряд, чтобы надпись не мигала
        awake = Sys.Asleep() ? Math.Min(awake, 0) - 1 : Math.Max(awake, 0) + 1;
        if (awake < -1) { pause = 0; Rest(); }
        else if (awake > 1 && !busy && !working)
        {
            await CheckPower();
            if (DateTime.Now >= next) await Poll();
        }
    }

    void Rest()
    {
        if (asleep) return;
        asleep = true; above = 0;
        ShowPrograms(new List<Proc>());
        UpdateStatus();
    }

    // Стрелка в заголовке столбца
    void ShowOrder()
    {
        for (int i = 0; i < 4; i++) F<Button>("Sort" + i).CommandParameter = F<Button>("cSort" + i).CommandParameter = order / 2 != i ? null : order % 2 == 0 ? "Up" : "Down";
    }

    void ShowPrograms(List<Proc> p, bool sort = false)
    {
        F<TextBlock>("ProcNames").Text = p.Count == 0 ? L.T("Нет активных процессов") : string.Join(", ", Proc.Sorted(p, 7).Select(x => x.Name).Distinct());
        F<TextBlock>("ProcNone").Visibility = Show(p.Count == 0);
        // Прежние строки остаются, меняются только числа
        var rows = Proc.Sorted(p.Select(x =>
        {
            Proc old = programs.Find(y => y.Id == x.Id && y.Path == x.Path);
            if (old != null && old != x) old.Set(x.Load, x.Memory);
            return old ?? x;
        }), order);
        // Под указателем мыши строки не переставляются
        if (!sort && (F<ItemsControl>("ProcList").IsMouseOver || F<ScrollViewer>("cProcScroll").IsMouseOver))
            rows = rows.OrderBy(x => programs.Contains(x) ? programs.IndexOf(x) : programs.Count).ToList();
        if (rows.SequenceEqual(programs)) return;
        F<ItemsControl>("ProcList").ItemsSource = F<ItemsControl>("cProcList").ItemsSource = programs = rows;
    }

    async Task Poll()
    {
        if (busy) return;
        if (Sys.Asleep()) { Rest(); return; }
        busy = true;
        bool shown = win.IsVisible;
        Task<string> q = Task.Run(() => ReadMetrics());
        var loads = shown ? Task.Run(() => Usage.Read()) : null;
        bool needInfo = adapter.Length == 0;
        string pow = shown || needInfo ? await Task.Run(() => Sys.Smi(needInfo ? "-q" : "-q -d POWER,PIDS")) : "";
        if (needInfo && Field(pow,"Bus Id") != "—")
        {
            adapter = pow;
            pci = Field(pow,"Bus Id");
            slowdown = Num(Field(pow,"GPU Slowdown Temp").Replace(" C",""));
        }
        string csv = await q;
        // У Blackwell этот датчик показывает температуру ядра
        string architecture = Field(adapter, "Product Architecture");
        bool canReadHot = architecture == "Pascal" || architecture == "Turing" ||
            architecture == "Ampere" || architecture == "Ada Lovelace" || architecture == "Ada";
        int perf = -1;
        if (shown && !Sys.Asleep())
        {
            string type = "—";
            hotSpot = await Task.Run(() => Thermal.Read(pci, canReadHot, out type, out perf));
            if (type != "—") memoryType = type;
        }
        else hotSpot = double.NaN;
        List<Proc> list = shown ? Sys.Programs(pow, await loads) : null;
        busy = false;
        string[] f = csv.Split(',');
        if (f.Length < 5 || f.Length != query.Split(',').Length)
        {
            refreshAfterFailure = true;
            next = DateTime.Now.AddSeconds(5);
            Say(L.T("Не удалось получить данные видеокарты: ") + csv);
            return;
        }
        if (refreshAfterFailure)
        {
            refreshAfterFailure = false;
            if (autoRestore && !refused && requested > 0) restorePending = true;
            if (noteText.Text.StartsWith(L.T("Не удалось получить данные видеокарты: "))) Say(null);
        }
        if (shown) watts = 0;
        foreach (string l in pow.Split('\n'))
            if ((l.Contains("Current Power Limit") || l.TrimStart().StartsWith("Power Limit")) && !l.Contains("N/A")) { watts = Num(l.Substring(l.IndexOf(':') + 1).Replace("W", "")); break; }
        double p = Num(f[0]), t = Num(f[1]), c = Num(f[3]);
        double u = Num(f[2]);
        asleep = false;
        currentMemory = Num(f[4]);
        DisplayMetrics(f,p,t,c,u,perf);
        if (shown) ShowPrograms(list);
        pause = activity == "Простой" ? Math.Min(30, Math.Max(4, pause * 2)) : 1.5;
        next = DateTime.Now.AddSeconds(shown ? Math.Min(4, pause) : win.IsVisible ? 0 : trayMode == 0 ? 60 : Math.Max(5,pause));
        if (!double.IsNaN(c)) { clock = c; above = limit > 0 && c > limit + 20 ? above + 1 : 0; }
        UpdateStatus();
    }

}

static class Program
{
    [STAThread]
    static void Main(string[] a)
    {
        if (!Updater.WaitForRestart(a)) return;
        WF.Application.EnableVisualStyles();
        // Без графического драйвера меньше расход памяти
        RenderOptions.ProcessRenderMode = RenderMode.SoftwareOnly;
        int language = Sys.Read("Language", L.Cur);
        if (language >= 0 && language <= 2) L.Cur = language;
        Mutex old;
        if (Mutex.TryOpenExisting("GPU-A2000-app", out old))
        {
            old.Dispose();
            MessageBox.Show(L.T("Завершите работу предыдущей версии: щёлкните её значок в области уведомлений правой кнопкой мыши и выберите «Выход»."), "Dell Precision GPU Control");
            return;
        }
        bool first;
        using (Mutex m = new Mutex(true, Sys.Name + "-app", out first))
        using (EventWaitHandle show = new EventWaitHandle(false, EventResetMode.AutoReset, Sys.Name + "-show"))
        {
            if (!first) { show.Set(); return; }
            Application app = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
            Ui ui = new Ui(a.Length > 0 && a[0] == "--tray");
            ThreadPool.RegisterWaitForSingleObject(show, delegate { app.Dispatcher.BeginInvoke(new Action(ui.Open)); }, null, -1, false);
            app.Run();
        }
    }
}
