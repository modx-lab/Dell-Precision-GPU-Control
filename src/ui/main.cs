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

partial class Ui
{
    readonly List<Action> texts = new List<Action>();
    bool found, compact;
    int theme;
    static readonly string[] Keys = { "Bg", "Fg", "Card", "Line", "Dim", "Muted", "Pri", "PriFg", "Off", "TabOn", "TabLine", "Bad", "Head", "Bar", "BarLine", "BarSplit", "LogoText", "Accent", "Soft", "Edge", "Good", "GoodBg", "Warn", "WarnBg", "Alarm", "AlarmBg", "Rest", "RestBg" };
    static readonly string[] DarkSet = { "#020618", "#F8FAFC", "#040A17", "#1B2030", "#90A1B9", "#1D293D", "#E2E8F0", "#0F172B", "#45556C", "#0B1224", "#3A475C", "#FF6467", "#0A1122", "#020618", "#1B2030", "#1B2030", "#5B8CFF", "#93C5FD", "#10213F", "#2A3650", "#4ADE80", "#0D2A24", "#FBBF24", "#292416", "#F87171", "#381B26", "#A3B1C6", "#1A2231" };
    static readonly string[] GraySet = { "#F0F0F0", "#000000", "#F0F0F0", "#DCDCDC", "#555555", "#E1E1E1", "#111111", "#FFFFFF", "#777777", "#FFFFFF", "#0078D7", "#B80000", "#FFFFFF", "#E9E9E9", "#DCDCDC", "#CFCFCF", "#2456D6", "#0067C0", "#DCEBF8", "#ADADAD", "#0B6B0B", "#D3ECD3", "#7A4B00", "#FBE6B8", "#B00000", "#F7D0D0", "#505050", "#E0E0E0" };
    static readonly string[] LightSet = { "#FFFFFF", "#020618", "#FFFFFF", "#E2E8F0", "#62748E", "#F1F5F9", "#0F172B", "#F8FAFC", "#A9B5C6", "#FFFFFF", "#E2E8F0", "#E7000B", "#F8FAFC", "#FFFFFF", "#E2E8F0", "#E2E8F0", "#2456D6", "#1D4ED8", "#EFF4FF", "#CBD5E1", "#166534", "#DCFCE7", "#92400E", "#FEF3C7", "#B91C1C", "#FEE2E2", "#475569", "#EEF2F6" };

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
        for (int i = 0; i < Keys.Length; i++) win.Resources[Keys[i]] = new SolidColorBrush((Color)ColorConverter.ConvertFromString(set[i]));
        Border bar = F<Border>("cBar");
        bar.Height = 32;
        Skin();
        bar.SetResourceReference(System.Windows.Documents.TextElement.FontFamilyProperty, Classic ? "Plain" : "Sans");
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
        Pages(); Fit(true);
    }

    void Skin()
    {
        Func<double, double, double, double, CornerRadius> round = (a, b, c, d) => Classic ? new CornerRadius(0) : new CornerRadius(a, b, c, d);
        win.Resources["RCard"] = round(10, 10, 10, 10); win.Resources["RTab"] = round(7, 7, 7, 7); win.Resources["RPill"] = round(6, 6, 6, 6);
        win.Resources["RTop"] = round(7, 7, 0, 0); win.Resources["RSide"] = round(8, 0, 0, 8);
        win.Resources["SubSize"] = Classic ? 11.5 : 12.0;
        foreach (Border view in new[] { F<Border>("Page"), F<Border>("InfoPage"), F<Border>("GraphPage") })
        {
            if (Classic)
            {
                view.Resources["Display"] = win.Resources["Plain"];
                view.SetResourceReference(System.Windows.Documents.TextElement.FontFamilyProperty, "Plain");
                System.Windows.Documents.TextElement.SetFontSize(view, 12.5);
            }
            else
            {
                view.Resources.Remove("Display");
                view.ClearValue(System.Windows.Documents.TextElement.FontFamilyProperty);
                view.ClearValue(System.Windows.Documents.TextElement.FontSizeProperty);
            }
        }
        foreach (string name in new[] { "Compact", "Auto", "Restore", "AutoUpdates" }) F<CheckBox>(name).Style = (Style)win.Resources[Classic ? "cSwitch" : "Switch"];
        F<Button>("Release").Style = F<Button>("CopyInfo").Style = (Style)win.Resources[Classic ? "cBtn" : "Btn2"];
        F<Button>("Updates").Style = (Style)win.Resources[Classic ? "cBtn" : "Btn"];
    }

    // Рамка фокуса видна только при переходе с клавиатуры
    void FocusLine(bool on) { if (on) win.Resources["FocusLine"] = win.Resources[Classic ? "Accent" : "Dim"]; else win.Resources["FocusLine"] = Brushes.Transparent; }

    string page;
    // null: главная
    void ShowPage(string name)
    {
        string from = page;
        page = name;
        Pages();
        if (name == null) Fit(true);
        F<ScrollViewer>("Scroll").ScrollToTop();
        if (name == "GraphPage") F<ScrollViewer>("GraphScroll").ScrollToTop();
        string focus;
        if (name != null) focus = name == "Page" ? "Back" : name == "GraphPage" ? "BackGraphs" : "BackInfo";
        else if (from == "GraphPage") focus = Classic ? "cGraphs" : "Graphs";
        else if (from == "InfoPage") focus = Classic ? "cInfoBtn" : "Info";
        else focus = Classic ? "cGear" : "Gear";
        F<Button>(focus).Focus();
    }

    static Visibility Show(bool on) { return on ? Visibility.Visible : Visibility.Collapsed; }
    void Pages()
    {
        F<Grid>("Classic").Visibility = Show(Classic && page == null);
        F<Grid>("Main").Visibility = Show(!Classic && page == null);
        F<Border>("Page").Visibility = Show(page == "Page"); F<Border>("InfoPage").Visibility = Show(page == "InfoPage");
        F<Border>("GraphPage").Visibility = Show(page == "GraphPage");
        win.Title = "Dell Precision GPU Control " + CurrentVersion;
    }

    // Раскладки: 0 обычная, 1 узкая
    static readonly double[] Widths = { 638, 418 };
    Grid Home { get { return F<Grid>(Classic ? "cMain" : "Main"); } }
    readonly double[] heights = new double[2];
    WindowState last = WindowState.Normal;

    void Form(int n)
    {
        bool narrow = n == 1;
        F<WrapPanel>("ThemeHead").Orientation = narrow ? Orientation.Vertical : Orientation.Horizontal;
        F<UniformGrid>("Themes").Columns = narrow ? 1 : 3;
        foreach (string name in new[] { "Gray", "Light", "Dark" }) F<RadioButton>(name).Style = (Style)win.Resources[narrow ? "ThemeRow" : "ThemeCard"];
        foreach (string name in new[] { "BatteryTabs", "UpdateButtons" })
        {
            DockPanel.SetDock(F<FrameworkElement>(name), narrow ? Dock.Bottom : Dock.Right);
            F<FrameworkElement>(name).Margin = narrow ? new Thickness(0, 7, 0, 0) : new Thickness(14, 0, 0, 0);
        }
        foreach (string name in new[] { "En", "Ru", "Uk", "Tray0", "Tray1", "Tray2", "Tray3", "Battery0", "Battery1", "Battery2", "Battery3" })
            F<RadioButton>(name).Padding = narrow ? new Thickness(7, 4, 7, 4) : new Thickness(11, 4, 11, 4);
        if (cards.Narrow != narrow) { cards.Narrow = narrow; cards.InvalidateMeasure(); }
        win.Resources["InfoPad"] = new Thickness(0, narrow ? 3 : 5, 0, narrow ? 3 : 5);
        if (Classic) { ClassicForm(narrow); return; }
        Columns("Main", narrow, 292, 12, true);
        Place("Left", narrow ? 1 : 0, 0, narrow ? 12 : 0); Place("Right", 0, narrow ? 0 : 2, 0);
        F<StackPanel>("LogoBox").Visibility = Show(!narrow);
        Profiles("", narrow);
        ProcessColumns("", narrow);
        F<DockPanel>("ProcBox").Height = 32 + 24 * 3;
        foreach (string name in new[] { "Gear", "Info", "Graphs" }) F<Button>(name).FontSize = narrow ? 11 : 13;
    }

    void Profiles(string prefix, bool narrow)
    {
        double[] parts = narrow ? new double[] { 54, 62, 88, 66 } : new double[] { 1, 1, 0, 0 };
        string[] names = { "Quiet", "Mid", "Full", "Hand" };
        for (int i = 0; i < 4; i++)
        {
            RadioButton choice = F<RadioButton>(prefix + names[i]);
            F<Grid>(prefix + "Profiles").ColumnDefinitions[i].Width = new GridLength(parts[i], GridUnitType.Star);
            Grid.SetRow(choice, narrow ? 0 : i / 2); Grid.SetColumn(choice, narrow ? i : i % 2);
            choice.Margin = new Thickness(3, !narrow && i > 1 ? 6 : 0, 3, 0);
            if (prefix == "c") choice.Style = (Style)win.Resources[narrow ? "cTileRow" : "cTile"]; else choice.MinHeight = narrow ? 44.5 : 0;
        }
    }

    void Columns(string name, bool narrow, double left, double gap, bool share = false)
    {
        var columns = F<Grid>(name).ColumnDefinitions;
        columns[0].Width = narrow ? new GridLength(1, GridUnitType.Star) : share ? new GridLength(0.82, GridUnitType.Star) : new GridLength(left);
        columns[1].Width = new GridLength(narrow ? 0 : gap);
        columns[2].Width = narrow ? new GridLength(0) : new GridLength(1, GridUnitType.Star);
    }
    void Place(string name, int row, int column, double top)
    {
        FrameworkElement e = F<FrameworkElement>(name);
        Grid.SetRow(e, row); Grid.SetColumn(e, column);
        e.Margin = new Thickness(0, top, 0, 0);
    }

    void Heights()
    {
        FrameworkElement main = Home;
        for (int i = 0; i < 2; i++)
        {
            Form(i); main.Measure(new Size(Widths[i], double.PositiveInfinity)); heights[i] = main.DesiredSize.Height + F<Border>("cBar").Height;
        }
    }

    void Resize()
    {
        double width = Widths[compact ? 1 : 0] + 18;
        if (win.SizeToContent != SizeToContent.Manual) { win.Width = width; Form(compact ? 1 : 0); return; }
        win.WindowState = WindowState.Normal;
        FrameworkElement main = Home; Visibility was = main.Visibility;
        main.Visibility = Visibility.Visible; Heights(); main.Visibility = was;
        IntPtr h = new WindowInteropHelper(win).Handle;
        double k = HwndSource.FromHwnd(h).CompositionTarget.TransformFromDevice.M11;
        System.Drawing.Rectangle a = WF.Screen.FromHandle(h).WorkingArea;
        double chrome = win.ActualHeight - F<DockPanel>("Shell").ActualHeight;
        win.Width = width; win.Height = Math.Min(a.Height * k, Math.Ceiling(chrome + heights[compact ? 1 : 0]));
        { win.Left = Math.Max(a.Left * k, Math.Min(win.Left, a.Right * k - win.Width)); win.Top = Math.Max(a.Top * k, Math.Min(win.Top, a.Bottom * k - win.Height)); }
        Fit(false);
    }

    void Fit(bool measure)
    {
        ScrollViewer view = F<ScrollViewer>("Scroll"); FrameworkElement main = Home; Grid root = F<Grid>("Root");
        double w = view.ActualWidth, h = F<DockPanel>("Shell").ActualHeight;
        if (win.SizeToContent != SizeToContent.Manual || w < 1 || h < 1) return;
        if (measure && main.Visibility == Visibility.Visible) Heights();
        int best = 1; double scale = 0;
        for (int i = compact ? 1 : 0; i < 2; i++)
        {
            double s = Math.Min(2, Math.Min(w / Widths[i], h / heights[i]));
            if (w >= Widths[i] * 0.85 && s > scale + 0.01) { best = i; scale = s; }
        }
        scale = scale > 0.999 && scale < 1.02 ? 1 : Math.Max(0.85, scale);
        Form(best);
        root.LayoutTransform = F<Border>("cBar").LayoutTransform = new ScaleTransform(scale, scale);
        root.InvalidateMeasure();
        double pageHeight = view.ActualHeight / scale;
        InfoHeight(pageHeight);
        F<Border>("GraphPage").Height = Math.Max(0, Math.Floor(pageHeight) - 1);
    }

    // Прокручиваются только карточки, 1 запас на округление
    void InfoHeight(double height) { F<Border>("InfoPage").Height = Math.Max(0, Math.Floor(height) - 1); }
    readonly Cards cards = new Cards { VerticalAlignment = VerticalAlignment.Top };
    void SetupCards()
    {
        Grid box = F<Grid>("InfoCards");
        foreach (UIElement card in box.Children.Cast<UIElement>().ToArray()) { box.Children.Remove(card); cards.Children.Add(card); }
        box.Children.Add(cards);
    }
    [DllImport("user32.dll")] static extern IntPtr SendMessage(IntPtr h, int m, IntPtr w, IntPtr l);
    [DllImport("dwmapi.dll")] static extern int DwmSetWindowAttribute(IntPtr h, int a, ref int v, int n);

    readonly Window win;
    readonly TextBlock laptop, gpu, boostText, autoText, noteText;
    readonly RadioButton quiet, mid, full;
    readonly Slider custom;
    readonly CheckBox boost, auto;
    readonly Border note;
    readonly StackPanel controls;
    readonly DispatcherTimer timer = new DispatcherTimer();
    readonly WF.NotifyIcon tray = new WF.NotifyIcon();
    readonly System.Drawing.Icon iconOn = Tray("on.ico"), iconOff = Tray("off.ico"), iconOnSleep = Tray("on-sleep.ico"), iconOffSleep = Tray("off-sleep.ico");
    bool working, boosting, starting;
    bool queuedAutomatic;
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
        Uri pack = new Uri("pack://application:,,,/");
        win.Resources["Sans"] = new FontFamily(pack, "./fonts/#Inter, Segoe UI");
        win.Resources["Display"] = new FontFamily(pack, "./fonts/#Inter Display, ./fonts/#Inter, Segoe UI");
        win.Resources["Plain"] = new FontFamily("Segoe UI");
        laptop = F<TextBlock>("BarLaptop"); gpu = F<TextBlock>("InfoGpu");
        boostText = F<TextBlock>("BoostText"); autoText = F<TextBlock>("AutoText"); noteText = F<TextBlock>("NoteText");
        quiet = F<RadioButton>("Quiet"); mid = F<RadioButton>("Mid"); full = F<RadioButton>("Full"); custom = F<Slider>("Custom");
        memory = F<Slider>("Memory");
        custom.SizeChanged += delegate { DrawMarks(""); };
        F<Slider>("cCustom").SizeChanged += delegate { DrawMarks("c"); };
        boost = F<CheckBox>("Boost"); auto = F<CheckBox>("Auto"); note = F<Border>("Note"); controls = F<StackPanel>("Controls");
        SetupCards();
        SetupGraphs();
        SetupProcesses("");
        SetupProcesses("c");
        Collect(win);
        RadioButton[] lang = { F<RadioButton>("Ru"), F<RadioButton>("Uk"), F<RadioButton>("En") };
        for (int i = 0; i < 3; i++)
        {
            int n = i;
            lang[i].IsChecked = i == L.Cur;
            lang[i].Click += delegate { L.Cur = n; Relabel(); try { Sys.Write("Language", n); } catch (Exception e) { Say(L.T("Failed to save the setting: ") + e.Message); } };
        }
        win.Icon = BitmapFrame.Create(Res("app.ico"), BitmapCreateOptions.None, BitmapCacheOption.OnLoad);
        win.MaxHeight = SystemParameters.WorkArea.Height;

        win.SourceInitialized += delegate { SetTheme(theme); };
        SetTheme(SavedTheme()); FocusLine(false);
        Pages();
        var themes = new Dictionary<string, int> { { "Dark", DarkTheme }, { "Light", LightTheme }, { "Gray", ClassicTheme } };
        foreach (var item in themes)
        {
            int n = item.Value; RadioButton choice = F<RadioButton>(item.Key);
            choice.IsChecked = n == theme;
            choice.Click += delegate { SetTheme(n); UpdateStatus(); choice.Focus(); try { Sys.Write("Theme", n); } catch (Exception e) { Say(L.T("Failed to save the setting: ") + e.Message); } };
        }
        CheckBox small = F<CheckBox>("Compact");
        small.IsChecked = compact = Sys.Read("Compact", 0) == 1;
        // Высота окна сразу как после опроса карты
        F<StackPanel>("MemoryRow").Visibility = Show(Sys.Read("MemoryRow", 1) == 1);
        Resize();
        small.Click += delegate { compact = small.IsChecked == true; Resize(); try { Sys.Write("Compact", compact ? 1 : 0); } catch (Exception e) { Say(L.T("Failed to save the setting: ") + e.Message); } };
        Options();
        SetupTable(0, F<Grid>("Table")); SetupTable(1, F<Grid>("cTable"));
        SetupClassic();
        F<Button>("Info").Click += delegate { ShowInfo(); ShowPage("InfoPage"); };
        F<Button>("BackInfo").Click += delegate { ShowPage(null); };
        F<Button>("Gear").Click += delegate { ShowPage("Page"); };
        F<Button>("Back").Click += delegate { ShowPage(null); };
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
        F<ScrollViewer>("ProcScroll").MouseLeave += delegate { ShowPrograms(programs); };
        F<ScrollViewer>("cProcScroll").MouseLeave += delegate { ShowPrograms(programs); };
        ShowOrder();
        win.PreviewKeyDown += delegate(object o, KeyEventArgs e) { if (e.Key == Key.Tab || e.Key >= Key.Left && e.Key <= Key.Down) FocusLine(true); if (e.Key == Key.Escape && page != null) { ShowPage(null); e.Handled = true; } };
        win.PreviewMouseDown += delegate { FocusLine(false); };
        win.StateChanged += delegate { if (win.WindowState == WindowState.Minimized) { win.Hide(); Slow(true); } else last = win.WindowState; };
        win.ContentRendered += delegate { win.SizeToContent = SizeToContent.Manual; win.MaxHeight = double.PositiveInfinity; Fit(true); };
        F<ScrollViewer>("Scroll").SizeChanged += delegate { Fit(false); };
        F<Grid>("Main").SizeChanged += delegate(object o, SizeChangedEventArgs e) { if (e.HeightChanged) Fit(true); };
        F<Grid>("cMain").SizeChanged += delegate(object o, SizeChangedEventArgs e) { if (e.HeightChanged) Fit(true); };
        win.Closed += delegate { Quit(); };
        quiet.Click += delegate { SetLimit(fQuiet); };
        mid.Click += delegate { SetLimit(fMid); };
        full.Click += delegate { SetLimit(0); };
        F<RadioButton>("Hand").Click += delegate { picked = true; ShowLimits(); Settle(); };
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
        WF.ToolStripItem mExit = m.Items.Add("", null, delegate { Quit(); });
        texts.Add(delegate { mOpen.Text = L.T("Show"); mExit.Text = L.T("Exit"); });
        tray.ContextMenuStrip = m;
        tray.MouseClick += delegate(object s, WF.MouseEventArgs e) { if (e.Button == WF.MouseButtons.Left) Open(); };

        timer.Tick += async delegate { await Tick(); };
        Slow(hidden);
        controls.IsEnabled = false;
        Relabel();
        tray.MouseMove += delegate { if (ready && !asleep && DateTime.Now > lastRead.AddSeconds(3)) next = DateTime.Now; };
        tray.Visible = true;
        StartUpdateChecks();
        if (!hidden) win.Show();
        win.Dispatcher.BeginInvoke(new Action(Init));
    }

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
    void ShowValues()
    {
        int mem = steps[(int)memory.Value]; bool number = controls.IsEnabled && (!Free || picked || working);
        string mhz = !controls.IsEnabled ? "—" : number ? custom.Value.ToString("0") : L.T("no limit"), vram = !controls.IsEnabled ? "—" : mem == 0 ? L.T("Auto") : mem.ToString();
        F<TextBlock>("CustomNum").Text = F<TextBlock>("cCore").Text = mhz;
        F<TextBlock>("MemoryNum").Text = F<TextBlock>("cMem").Text = vram;
    }

    void Arrows(Slider slider, int step, params string[] names)
    {
        foreach (string name in names)
        {
            F<RepeatButton>(name + "Dn").Click += delegate { slider.Value -= step; };
            F<RepeatButton>(name + "Up").Click += delegate { slider.Value += step; };
        }
    }

    void Pick()
    {
        ShowValues();
        if (syncing) return;
        picked = true;
        ShowLimits();
        Settle();
    }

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
        F<DockPanel>("BoostRow").ToolTip = L.T("Disables Dynamic Boost, which raises the graphics card power limit");
        F<Button>("Reset").ToolTip = L.T("Reset min, avg and max");
        Pages();
        F<TextBlock>("QuietText").Text = fQuiet.ToString(); F<TextBlock>("MidText").Text = fMid.ToString(); F<TextBlock>("FullText").Text = L.T("no limit");
        F<TextBlock>("AutoSize").Text = L.T("In the notification area, with the clock limited to ") + "0000" + L.T(" MHz");
        if (Sys.Laptop.Length > 0) { laptop.Text = Sys.Laptop; gpu.Text = found ? Sys.Gpu : L.T("No NVIDIA graphics card detected"); }
        UpdateBoost(); ShowStats(); UpdateStatus(); ShowPrograms(programs); Fit(true);
        if (ready) { var t = Poll(); }
    }

    // Поток не закрывать: его читает WPF
    static Stream Res(string n) { return Assembly.GetExecutingAssembly().GetManifestResourceStream(n); }
    static System.Drawing.Icon Tray(string n) { using (Stream s = Res(n)) return new System.Drawing.Icon(s, WF.SystemInformation.SmallIconSize); }
    void Slow(bool on) { timer.Interval = TimeSpan.FromSeconds(on ? 5 : 1); }

    bool closing;
    void Quit()
    {
        if (closing) return;
        closing = true;
        settle.Stop();
        graphTimer.Stop();
        updateTimer.Stop();
        timer.Stop();
        Microsoft.Win32.SystemEvents.PowerModeChanged -= OnPowerMode;
        var menu = tray.ContextMenuStrip;
        tray.Dispose();
        if (menu != null) menu.Dispose();
        iconOn.Dispose();
        iconOff.Dispose();
        iconOnSleep.Dispose();
        iconOffSleep.Dispose();
        if (numeric != null) numeric.Dispose();
        Application.Current.Shutdown();
    }

    public void Open()
    {
        FocusLine(false); win.Show(); win.WindowState = last; win.Activate(); Slow(false);
        UpdateStatus();
        if (ready) { var t = Poll(); }
    }

    void Say(string s)
    {
        noteText.Text = F<TextBlock>("NoteText2").Text = s ?? "";
        note.Visibility = F<Border>("Note2").Visibility = string.IsNullOrEmpty(s) ? Visibility.Collapsed : Visibility.Visible;
        F<Button>("Retry").Visibility = Show(refused && !unsupported && !string.IsNullOrEmpty(s));
    }

    static int AvailableMemory(int[] available, int saved)
    {
        return Array.IndexOf(available, saved) >= 0 ? saved : 0;
    }

    async void Init()
    {
        found = await Task.Run(() => Sys.Detect());
        // После входа в Windows драйвер готов не сразу
        for (int i = 0; i < 5 && !found; i++) { await Task.Delay(3000); found = await Task.Run(() => Sys.Detect()); }

        fQuiet = (int)Math.Round(Sys.MaxClock * 0.48 / 50) * 50;
        fMid = (int)Math.Round(Sys.MaxClock * 0.57 / 50) * 50;
        int savedMemory = Sys.Read("MemoryMHz", 0);
        if (found)
        {
            steps = await Task.Run(() => Sys.MemorySteps());
            // Сразу после входа в Windows список частот может быть неполным.
            for (int i = 0; i < 2 && savedMemory > 0 && Array.IndexOf(steps, savedMemory) < 0; i++)
            {
                await Task.Delay(1500);
                if (Sys.Asleep()) break;
                steps = await Task.Run(() => Sys.MemorySteps());
            }
        }
        if (steps.Length > 1)
        {
            presetMemory = Sys.PresetMemory(steps);
            memory.Maximum = steps.Length - 1;
        }
        syncing = true; custom.Maximum = Sys.MaxClock; syncing = false;
        SetSliders((fQuiet + fMid) / 2 / 25 * 25, 0);
        F<Button>("Reset").IsEnabled = found;
        Relabel();
        if ((F<StackPanel>("MemoryRow").Visibility == Visibility.Visible) != (steps.Length > 1))
        {
            F<StackPanel>("MemoryRow").Visibility = Show(steps.Length > 1);
            if (found) SaveOption("MemoryRow", steps.Length > 1 ? 1 : 0);
            Resize();
        }
        bool want = Sys.Read("Autostart", 1) != 0;
        auto.IsChecked = want; UpdateStatus();
        if (want) await SetAuto(true);
        if (!found) { initialized = true; UpdateStatus(); Say(L.T("Make sure that the graphics card is enabled and the NVIDIA driver is installed, then restart the application.")); return; }

        int saved = Sys.Read("LimitMHz", 0); bool limited = saved >= 300 && saved <= Sys.MaxClock;
        savedMemory = AvailableMemory(steps, savedMemory);
        acClock = limited ? saved : 0;
        acMemory = limited ? savedMemory : 0;
        if (Profile() != 0) { await CheckPower(); limited = false; }
        else if (limited) { SetSliders(saved, savedMemory); await Apply(saved, savedMemory, true); }
        controls.IsEnabled = true; UpdateStatus();
        // Windows могла включить устройство обратно
        if (Sys.Read("NoBoost", 0) == 1 && Sys.BoostState() == 1) await SetBoost(true);
        await Poll();
        initialized = ready = true; timer.Start();
        for (int i = 0; i < 4 && limited && refused && !unsupported; i++) { await Task.Delay(5000); if (!installing && requested == 0 && refused) await Apply(saved, savedMemory, true); }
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

    async Task Apply(int mhz, int mem, bool automatic = false)
    {
        if (working) { queued = mhz; queuedMemory = mem; queuedAutomatic = automatic; return; }
        if (!automatic) { restorePending = false; resumeAttempts = 0; }
        working = true; Hold(true);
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
        string msg = unsupported ? L.T("Clock limits are not supported by this graphics card.") : refused ? L.T("Command rejected by the driver: ") + r.Replace("\r\n", " ") : null;
        bool coreOk = !refused;
        if (unsupported) features.Core = false;
        else if (coreOk && mhz > 0) features.Core = true;
        bool memoryOk = false;
        if (steps.Length > 1 && (coreOk || mhz == 0) && (mem > 0 || memoryLimit > 0 || mhz == 0))
        {
            string error = "";
            if (await Task.Run(() => Sys.SetMemory(steps[1], mem, out error)))
            {
                memoryLimit = mem;
                memoryOk = true;
                if (mem > 0) features.Memory = true;
            }
            else
            {
                msg = (msg == null ? "" : msg + " ") + L.T("Could not change the VRAM limit. ") + error;
                if (error.IndexOf("not supported", StringComparison.OrdinalIgnoreCase) >= 0) features.Memory = false;
                if (mem == 0) refused = true;
                if (queued < 0) SetSliders(0, memoryLimit);
            }
        }
        try
        {
            if (!automatic && activeProfile == 0)
            {
                if (coreOk) { acClock = mhz; Sys.Write("LimitMHz", mhz); }
                if (memoryOk || (coreOk && mem == 0 && (steps.Length > 1 || mhz == 0))) { acMemory = memoryLimit; Sys.Write("MemoryMHz", memoryLimit); }
            }
        }
        catch (Exception e) { msg = L.T("Failed to save the setting: ") + e.Message; }
        Say(msg);
        working = false; Hold(false);
        if (queued >= 0) { int q = queued; queued = -1; await Apply(q, queuedMemory, queuedAutomatic); return; }
        UpdateStatus();
    }

    void ShowLimits()
    {
        bool ok = limit > 0 && !refused && above < 3, broken = !ok && (limit > 0 || refused), free = Free, bad = broken || !found && initialized;
        bool isQuiet = ok && requested == fQuiet && memoryLimit == presetMemory;
        bool isMid = ok && requested == fMid && memoryLimit == presetMemory;
        bool manual = ok && !isQuiet && !isMid;
        string at = limit + (memoryLimit > 0 ? " / " + memoryLimit : "") + L.T(" MHz");
        string tip = ok ? L.T("The limit has been applied by the driver") : refused ? L.T("The limit was rejected by the driver") :
            limit > 0 ? L.T("Limit set to ") + limit + L.T(" MHz, actual core clock ") + clock.ToString("0") + L.T(" MHz") : L.T("No clock limit is set");
        if (memoryLimit > 0) tip += "\nVRAM: " + memoryLimit + L.T(" MHz");
        F<Border>("Presets").ToolTip = F<TextBlock>("Limit").ToolTip = tip;
        F<TextBlock>("Limit").Text = !found ? "—" : ok ? at : L.T(broken ? "Not in effect" : "No limit");
        F<TextBlock>("Limit").SetResourceReference(TextBlock.ForegroundProperty, bad ? "Bad" : "Fg");
        ShowValues();
        if (working || !controls.IsEnabled) return;

        F<RadioButton>("cHand").Tag = F<TextBlock>("HandText").Text = picked || manual ? custom.Value.ToString("0") : L.T("custom");
        string profile = picked || broken || manual || !isQuiet && !isMid && !free ? "Hand" : isQuiet ? "Quiet" : isMid ? "Mid" : "Full";
        F<RadioButton>(profile).IsChecked = F<RadioButton>("c" + profile).IsChecked = true;
    }

    void UpdateStatus()
    {
        if (closing) return;
        bool ok = limit > 0 && !refused && above < 3;
        bool broken = !ok && (limit > 0 || refused);
        SetTray(asleep ? ok ? iconOnSleep : iconOffSleep : ok ? iconOn : iconOff);
        bool isQuiet = requested == fQuiet && memoryLimit == presetMemory;
        bool isMid = requested == fMid && memoryLimit == presetMemory;
        string mode = broken ? L.T("Not in effect") : !ok ? L.T("Standard") :
            (isQuiet ? L.T("Quiet") : isMid ? L.T("Balanced") : L.T("Manual")) + ": " + limit + (memoryLimit > 0 ? " / " + memoryLimit : "") + L.T(" MHz");
        SetTrayTip(TrayTip(mode, ok));
        if (ready && !win.IsVisible) return;
        ShowLimits(); ShowBar();
        ShowCaps();
        if (page == "InfoPage") ShowInfo();
        ShowTable();
        autoText.Text = auto.IsChecked != true ? L.T("Disabled. The limit is not retained after a restart") :
            limit > 0 && !refused ? L.T("In the notification area, with the clock limited to ") + limit + L.T(" MHz") : L.T("In the notification area");
    }

    void UpdateBoost()
    {
        int st = Sys.BoostState();
        boost.IsChecked = st == 0; boost.IsEnabled = st >= 0;
        boostText.Text = F<TextBlock>("cBoost").Text = L.T(st < 0 ? "Dynamic Boost not detected" : st == 0 ? "Dynamic Boost is disabled" : "Dynamic Boost is enabled");
    }

    async Task SetBoost(bool disable)
    {
        boosting = true; Hold(true);
        boostText.Text = F<TextBlock>("cBoost").Text = disable ? L.T("Disabling Dynamic Boost…") : L.T("Enabling Dynamic Boost…");
        string err = await Task.Run(() => Sys.SetBoost(!disable));
        if (err == null) try { Sys.Write("NoBoost", disable ? 1 : 0); } catch (Exception e) { err = L.T("Failed to save the setting: ") + e.Message; }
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
        if (err != null) { auto.IsChecked = !on; Say(L.T("Failed to configure startup: ") + err); }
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
        if (closing || suspended) return;
        if (win.IsVisible) ShowBar();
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
        RecordSample(null);
        asleep = true; above = 0;
        ShowPrograms(new List<Proc>());
        UpdateStatus();
    }

    void ShowOrder()
    {
        for (int i = 0; i < 4; i++) F<Button>("Sort" + i).CommandParameter = F<Button>("cSort" + i).CommandParameter = order / 2 != i ? null : order % 2 == 0 ? "Up" : "Down";
    }

    readonly Dictionary<int, int> programPositions = new Dictionary<int, int>();

    void ShowPrograms(List<Proc> p, bool sort = false)
    {
        F<TextBlock>("ProcNone").Visibility = Show(p.Count == 0);
        programPositions.Clear();
        for (int i = 0; i < programs.Count; i++) programPositions[programs[i].Id] = i;
        // Прежние строки остаются, меняются только числа
        var rows = Proc.Sorted(p.Select(x =>
        {
            int index;
            if (!programPositions.TryGetValue(x.Id, out index)) return x;
            Proc old = programs[index];
            if (old.Path != x.Path) return x;
            if (old != x) old.Set(x.Load, x.Memory);
            return old;
        }), order);
        // Под указателем мыши строки не переставляются
        if (!sort && (F<ScrollViewer>("ProcScroll").IsMouseOver || F<ScrollViewer>("cProcScroll").IsMouseOver))
            rows = rows.OrderBy(x =>
            {
                int index;
                return programPositions.TryGetValue(x.Id, out index) && programs[index] == x ? index : programs.Count;
            }).ToList();
        if (rows.SequenceEqual(programs)) return;
        F<ItemsControl>("ProcList").ItemsSource = F<ItemsControl>("cProcList").ItemsSource = programs = rows;
    }

    void ResetSensors()
    {
        sensors.Reset();
        Thermal.ResetClocks();
    }

    async Task Poll()
    {
        if (busy || closing || suspended) return;
        if (Sys.Asleep()) { Rest(); return; }
        busy = true;
        int cycle = powerCycle;
        try { await PollActiveGpu(cycle); }
        finally
        {
            busy = false;
            // Дождаться старого чтения, прежде чем сбрасывать состояние датчиков.
            if (cycle != powerCycle) ResetSensors();
        }
    }

    async Task PollActiveGpu(int cycle)
    {
        bool shown = win.IsVisible;
        string error = "";
        string device = adapter.Length == 0 ? "" : pci;
        var q = Task.Run(() => sensors.Read(device, shown, out error));
        var loads = shown ? Task.Run(() => Usage.Read()) : null;
        bool needInfo = adapter.Length == 0;
        string pow = needInfo ? await Task.Run(() => Sys.Smi("-q")) : "";
        GpuMetrics metrics = await q;
        if (closing || cycle != powerCycle) return;
        string busId = needInfo ? Field(pow,"Bus Id") : "—";
        if (busId != "—")
        {
            adapter = pow;
            pci = busId;
            slowdown = Num(Field(pow,"GPU Slowdown Temp").Replace(" C",""));
        }
        // Отчёт nvidia-smi нужен, только если NVML не дал процессы
        bool direct = metrics != null && metrics.Processes != null;
        if (shown && !needInfo && !direct) pow = await Task.Run(() => Sys.Smi("-q -d POWER,PIDS"));
        if (closing || cycle != powerCycle) return;
        // У Blackwell этот датчик показывает температуру ядра
        bool canReadHot = architecture == "Pascal" || architecture == "Turing" ||
            architecture == "Ampere" || architecture == "Ada Lovelace" || architecture == "Ada";
        int perf = -1;
        if (shown && !Sys.Asleep())
        {
            string type = "—";
            double temperature = await Task.Run(() => Thermal.Read(pci, canReadHot, out type, out perf));
            if (closing || cycle != powerCycle) return;
            hotSpot = temperature;
            if (type != "—") memoryType = type;
        }
        else hotSpot = double.NaN;
        var usage = shown ? await loads : null;
        if (closing || cycle != powerCycle) return;
        List<Proc> list = shown ? Sys.Programs(direct ? metrics.Processes.ToDictionary(id => id, id => "") : Sys.ParsePrograms(pow), usage) : null;
        if (metrics == null)
        {
            RecordSample(null);
            features.Source = "—";
            watts = hotSpot = currentTemp = currentPower = currentMemory = load = encoder = decoder = double.NaN;
            for (int i = 0; i < now.Length; i++) now[i] = double.NaN;
            ShowPrograms(new List<Proc>());
            ShowStats();
            UpdateStatus();
            refreshAfterFailure = true;
            next = DateTime.Now.AddSeconds(5);
            Say(L.T("Failed to read data from the graphics card: ") + error);
            return;
        }
        if (refreshAfterFailure)
        {
            refreshAfterFailure = false;
            if (autoRestore && !refused && requested > 0) restorePending = true;
            if (noteText.Text.StartsWith(L.T("Failed to read data from the graphics card: "))) Say(null);
        }
        lastRead = DateTime.Now;
        ReadTelemetry(metrics, pow, shown);
        double c = metrics.Core;
        asleep = false;
        currentMemory = metrics.Memory;
        DisplayMetrics(metrics,perf);
        if (shown && win.IsVisible) ShowPrograms(list);
        pause = activity == "Idle" ? Math.Min(30, Math.Max(4, pause * 2)) : 1.5;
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
        Mutex old;
        if (Mutex.TryOpenExisting("GPU-A2000-app", out old))
        {
            old.Dispose();
            MessageBox.Show(L.T("Close the previous version: right-click its icon in the notification area and select “Выход” (Exit)."), "Dell Precision GPU Control");
            return;
        }
        bool first;
        using (Mutex m = new Mutex(true, Sys.Name + "-app", out first))
        using (EventWaitHandle show = new EventWaitHandle(false, EventResetMode.AutoReset, Sys.Name + "-show"))
        {
            if (!first) { show.Set(); return; }
            try { Sys.Migrate(); }
            catch (Exception e)
            {
                MessageBox.Show(L.T("Failed to save the setting: ") + e.Message, "Dell Precision GPU Control");
                return;
            }
            int language = Sys.Read("Language", L.Cur);
            if (language >= 0 && language <= 2) L.Cur = language;
            Application app = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
            Ui ui = new Ui(a.Length > 0 && a[0] == "--tray");
            ThreadPool.RegisterWaitForSingleObject(show, delegate { app.Dispatcher.BeginInvoke(new Action(ui.Open)); }, null, -1, false);
            app.Run();
        }
    }
}
