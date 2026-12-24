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
    // Палитра slate из shadcn-admin (src/styles/theme.css).
    static readonly string[] Keys = { "Bg", "Fg", "Card", "Line", "Dim", "Muted", "Pri", "PriFg", "Off", "TabOn", "TabLine", "Bad" };
    static readonly string[] DarkSet = { "#020618", "#F8FAFC", "#040A17", "#1B2030", "#90A1B9", "#1D293D", "#E2E8F0", "#0F172B", "#45556C", "#0B1224", "#3A475C", "#FF6467" };
    static readonly string[] LightSet = { "#FFFFFF", "#020618", "#FFFFFF", "#E2E8F0", "#62748E", "#F1F5F9", "#0F172B", "#F8FAFC", "#A9B5C6", "#FFFFFF", "#E2E8F0", "#E7000B" };

    // 0 тёмная, 1 светлая, 2 как в Windows
    void SetTheme(int t)
    {
        theme = t;
        object v = t == 2 ? Microsoft.Win32.Registry.GetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize", "AppsUseLightTheme", 1) : null;
        bool light = t == 1 || t == 2 && !(v is int && (int)v == 0);
        string[] set = light ? LightSet : DarkSet;
        win.Resources["Accent"] = new SolidColorBrush(light ? Color.FromRgb(29,78,216) : Color.FromRgb(147,197,253));
        for (int i = 0; i < Keys.Length; i++) win.Resources[Keys[i]] = new SolidColorBrush((Color)ColorConverter.ConvertFromString(set[i]));
        IntPtr h = new WindowInteropHelper(win).Handle;
        int on = light ? 0 : 1;
        if (h != IntPtr.Zero)
        {
            HwndSource.FromHwnd(h).CompositionTarget.BackgroundColor = ((SolidColorBrush)win.Resources["Bg"]).Color;
            DwmSetWindowAttribute(h, 20, ref on, 4);
            // Windows 10 не перерисовывает заголовок сама.
            IntPtr a = new IntPtr(win.IsActive ? 1 : 0), b = new IntPtr(win.IsActive ? 0 : 1);
            SendMessage(h, 0x86, b, IntPtr.Zero); SendMessage(h, 0x86, a, IntPtr.Zero);
        }
    }

    // null возвращает на главную.
    void ShowPage(string name)
    {
        string from = F<Border>("ProcPage").Visibility == Visibility.Visible ? "ProcCard" : F<Border>("InfoPage").IsVisible ? "Info" : "Gear";
        foreach (string p in new[] { "Page", "ProcPage", "InfoPage" }) F<Border>(p).Visibility = p == name ? Visibility.Visible : Visibility.Collapsed;
        F<StackPanel>("Main").Visibility = name == null ? Visibility.Visible : Visibility.Collapsed;
        if (name == null) Fit(true);
        F<ScrollViewer>("Scroll").ScrollToTop();
        F<Button>(name == null ? from : name == "Page" ? "Back" : name == "InfoPage" ? "BackInfo" : "Back2").Focus();
    }

    // Раскладки: 0 обычная, 1 широкая (нижние карточки рядом), 2 узкая (показатели в два ряда).
    static readonly double[] Widths = { 600, 760, 400 };
    readonly double[] heights = new double[3];
    WindowState last = WindowState.Normal;

    void Form(int n)
    {
        bool wide = n == 1;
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
        StackPanel main = F<StackPanel>("Main");
        for (int i = 0; i < 3; i++) { Form(i); main.Measure(new Size(Widths[i], double.PositiveInfinity)); heights[i] = main.DesiredSize.Height; }
    }

    // Размер окна для обычного или компактного режима: по высоте главной страницы.
    void Resize()
    {
        double width = compact ? 420 : 620;
        if (win.SizeToContent != SizeToContent.Manual) { win.Width = width; Form(compact ? 2 : 0); return; }
        win.WindowState = WindowState.Normal;
        StackPanel main = F<StackPanel>("Main"); Visibility was = main.Visibility;
        main.Visibility = Visibility.Visible; Heights(); main.Visibility = was;
        IntPtr h = new WindowInteropHelper(win).Handle;
        double k = HwndSource.FromHwnd(h).CompositionTarget.TransformFromDevice.M11;
        System.Drawing.Rectangle a = WF.Screen.FromHandle(h).WorkingArea;
        double chrome = win.ActualHeight - F<ScrollViewer>("Scroll").ActualHeight;
        win.Width = width; win.Height = Math.Min(a.Height * k, Math.Ceiling(chrome + heights[compact ? 2 : 0]));
        { win.Left = Math.Max(a.Left * k, Math.Min(win.Left, a.Right * k - win.Width)); win.Top = Math.Max(a.Top * k, Math.Min(win.Top, a.Bottom * k - win.Height)); }
        Fit(false);
    }

    // Выбирает раскладку, которая лучше заполняет окно, и масштаб от 85 до 200 %.
    void Fit(bool measure)
    {
        ScrollViewer view = F<ScrollViewer>("Scroll"); StackPanel main = F<StackPanel>("Main"); Grid root = F<Grid>("Root");
        double w = view.ActualWidth, h = view.ActualHeight;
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
        root.LayoutTransform = new ScaleTransform(scale, scale);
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
    // Пока команда выполняется, переключатели не гаснут и не возвращаются в старое положение, иначе окно мигает.
    bool working, boosting, starting;
    int queued = -1, queuedMemory, memoryLimit, presetMemory;
    int[] steps = { 0 };
    Slider memory;
    bool busy, ready, refused, unsupported, asleep;
    DateTime next;
    List<KeyValuePair<string, string>> programs = new List<KeyValuePair<string, string>>();
    int limit, requested, above, awake, fQuiet = 1000, fMid = 1200;
    double clock, watts, pause;
    double currentMemory = double.NaN;

    T F<T>(string n) where T : class { return (T)win.FindName(n); }

    public Ui(bool hidden)
    {
        using (Stream s = Assembly.GetExecutingAssembly().GetManifestResourceStream("ui.xaml")) win = (Window)XamlReader.Load(s);
        // Inter встроен в программу (папка fonts в ресурсах), Segoe UI только запасной.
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
        SetTheme(Math.Max(0, Math.Min(2, Sys.Read("Theme", 0))));
        RadioButton[] themes = { F<RadioButton>("Dark"), F<RadioButton>("Light"), F<RadioButton>("Auto2") };
        for (int i = 0; i < 3; i++)
        {
            int n = i;
            themes[i].IsChecked = i == theme;
            themes[i].Click += delegate { SetTheme(n); try { Sys.Write("Theme", n); } catch (Exception e) { Say(L.T("Не удалось сохранить параметр: ") + e.Message); } };
        }
        Microsoft.Win32.SystemEvents.UserPreferenceChanged += delegate { win.Dispatcher.BeginInvoke(new Action(delegate { if (theme == 2) SetTheme(2); })); };
        CheckBox small = F<CheckBox>("Compact");
        small.IsChecked = compact = Sys.Read("Compact", 0) == 1;
        Resize();
        small.Click += delegate { compact = small.IsChecked == true; Resize(); try { Sys.Write("Compact", compact ? 1 : 0); } catch (Exception e) { Say(L.T("Не удалось сохранить параметр: ") + e.Message); } };
        Options();
        F<Button>("Info").Click += delegate { ShowInfo(); ShowPage("InfoPage"); };
        F<Button>("BackInfo").Click += delegate { ShowPage(null); };
        F<Button>("Gear").Click += delegate { ShowPage("Page"); };
        F<Button>("ProcCard").Click += delegate { ShowPage("ProcPage"); };
        F<Button>("Back").Click += delegate { ShowPage(null); };
        F<Button>("Back2").Click += delegate { ShowPage(null); };
        win.PreviewKeyDown += delegate(object o, KeyEventArgs e) { if (e.Key == Key.Escape && !F<StackPanel>("Main").IsVisible) { ShowPage(null); e.Handled = true; } };
        win.StateChanged += delegate { if (win.WindowState == WindowState.Minimized) { win.Hide(); Slow(true); } else last = win.WindowState; };
        // Первую высоту окно берёт по содержимому, дальше содержимое подстраивается под окно.
        win.ContentRendered += delegate { win.SizeToContent = SizeToContent.Manual; win.MaxHeight = double.PositiveInfinity; Fit(true); };
        F<ScrollViewer>("Scroll").SizeChanged += delegate { Fit(false); };
        F<StackPanel>("Main").SizeChanged += delegate(object o, SizeChangedEventArgs e) { if (e.HeightChanged) Fit(true); };
        win.Closed += delegate { Quit(); };
        quiet.Click += delegate { SetLimit(fQuiet); };
        mid.Click += delegate { SetLimit(fMid); };
        full.Click += delegate { SetLimit(0); };
        F<Button>("Apply").Click += delegate { ApplyCustom(); };
        custom.KeyDown += delegate(object o, KeyEventArgs e) { if (e.Key == Key.Enter) ApplyCustom(); };
        memory.KeyDown += delegate(object o, KeyEventArgs e) { if (e.Key == Key.Enter) ApplyCustom(); };
        memory.ValueChanged += delegate { ShowCustom(); };
        custom.ValueChanged += delegate { ShowCustom(); };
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
        if (!hidden) win.Show();
        win.Dispatcher.BeginInvoke(new Action(Init));
    }

    // Запоминает все подписи разметки, для которых есть перевод.
    void Collect(DependencyObject o)
    {
        TextBlock b = o as TextBlock; Run r = o as Run; Button u = o as Button;
        if (b != null && b.Inlines.Count == 1 && L.Has(b.Text)) { string k = b.Text; texts.Add(delegate { b.Text = L.T(k); }); return; }
        if (r != null && L.Has(r.Text)) { string k = r.Text; texts.Add(delegate { r.Text = L.T(k); }); }
        if (u != null && L.Has(u.Content as string)) { string k = (string)u.Content; texts.Add(delegate { u.Content = L.T(k); }); }
        RadioButton q = o as RadioButton;
        if (q != null && L.Has(q.Content as string)) { string k = (string)q.Content; texts.Add(delegate { q.Content = L.T(k); }); }
        string a = System.Windows.Automation.AutomationProperties.GetName(o);
        if (L.Has(a)) texts.Add(delegate { System.Windows.Automation.AutomationProperties.SetName(o, L.T(a)); });
        foreach (object c in LogicalTreeHelper.GetChildren(o)) if (c is DependencyObject) Collect((DependencyObject)c);
    }

    void ShowCustom()
    {
        int value = steps[(int)memory.Value];
        F<TextBlock>("MemoryValue").Text = value == 0 ? L.T("Авто") : value + L.T(" МГц");
        F<Run>("CustomNum").Text = custom.Value.ToString("0");
        F<Run>("CustomUnit").Text = L.T(" МГц");
    }

    void Relabel()
    {
        foreach (Action a in texts) a();
        if (F<Button>("Updates").IsEnabled)
        {
            F<TextBlock>("UpdateStatus").Text = "v" + CurrentVersion;
            F<Button>("Release").Visibility = Visibility.Collapsed;
        }
        F<Button>("Info").ToolTip = L.T("О программе");
        F<Button>("Gear").ToolTip = L.T("Настройки");
        F<TextBlock>("QuietText").Text = L.T("до ") + fQuiet + L.T(" МГц"); F<TextBlock>("MidText").Text = L.T("до ") + fMid + L.T(" МГц");
        mQuiet.Text = L.T("Тихий, до ") + fQuiet + L.T(" МГц"); mMid.Text = L.T("Средний, до ") + fMid + L.T(" МГц");
        ShowCustom();
        if (steps.Length > 1)
        {
            F<TextBlock>("ClockTitle").Text = L.T("Ядро и видеопамять");
            F<TextBlock>("ClockHint").Text = L.T("Ядро / видеопамять, МГц");
            F<TextBlock>("CoreLabel").Text = L.T("Ядро");
            string value = presetMemory == 0 ? L.T("Авто") : presetMemory.ToString();
            F<TextBlock>("QuietText").Text = fQuiet + " / " + value;
            F<TextBlock>("MidText").Text = fMid + " / " + value;
            string suffix = " · VRAM " + value + (presetMemory == 0 ? "" : L.T(" МГц"));
            mQuiet.Text += suffix;
            mMid.Text += suffix;
        }
        F<TextBlock>("AutoSize").Text = L.T("В области уведомлений, с пределом частоты ") + "0000" + L.T(" МГц");
        if (Sys.Laptop.Length > 0) { laptop.Text = Sys.Laptop; gpu.Text = found ? Sys.Gpu : L.T("Видеокарта NVIDIA не обнаружена"); }
        UpdateBoost(); UpdateStatus(); ShowPrograms(programs); Fit(true);
        if (ready) { var t = Poll(); }
    }

    // Поток не закрываем: из файла значка WPF сам берёт кадр нужного размера.
    static Stream Res(string n) { return Assembly.GetExecutingAssembly().GetManifestResourceStream(n); }
    static System.Drawing.Icon Tray(string n) { using (Stream s = Res(n)) return new System.Drawing.Icon(s, WF.SystemInformation.SmallIconSize); }
    void Slow(bool on) { timer.Interval = TimeSpan.FromSeconds(on ? 5 : 1); }
    void Quit()
    {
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
    }

    async void Init()
    {
        found = await Task.Run(() => { Sys.Migrate(); return Sys.Detect(); });
        // Сразу после входа в Windows драйвер может быть ещё не готов.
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
        custom.Maximum = Sys.MaxClock; custom.Value = (fQuiet + fMid) / 2;
        Relabel();
        if (compact || (steps.Length > 1 && win.IsVisible)) Resize();
        bool want = Sys.Read("Autostart", 1) != 0;
        auto.IsChecked = want; UpdateStatus();
        if (want) await SetAuto(true);
        if (!found) { Say(L.T("Убедитесь, что видеокарта включена и драйвер NVIDIA установлен, затем перезапустите программу.")); return; }

        // До этой команды ни одно положение не выделено, иначе переключатель сначала показывает «Стандартный».
        int saved = Sys.Read("LimitMHz", 0); bool limited = saved >= 300 && saved <= Sys.MaxClock;
        int savedMemory = Sys.Read("MemoryMHz", 0);
        if (Array.IndexOf(steps, savedMemory) < 0) savedMemory = 0;
        acClock = limited ? saved : 0;
        acMemory = limited ? savedMemory : 0;
        if (Profile() != 0) { await CheckPower(); limited = false; }
        else if (limited) { custom.Value = saved; memory.Value = Array.IndexOf(steps, savedMemory); await Apply(saved, savedMemory); }
        controls.IsEnabled = true; UpdateStatus();
        // Драйвер или Windows могли включить устройство обратно.
        if (Sys.Read("NoBoost", 0) == 1 && Sys.BoostState() == 1) await SetBoost(true);
        await Poll();
        ready = true; timer.Start();
        for (int i = 0; i < 4 && limited && refused && !unsupported; i++) { await Task.Delay(5000); if (requested == 0 && refused) await Apply(saved, savedMemory); }
    }

    async void ApplyCustom() { await Apply((int)custom.Value, steps[(int)memory.Value]); }

    public async void SetLimit(int mhz)
    {
        int mem = mhz == fQuiet || mhz == fMid ? presetMemory : 0;
        if (mhz > 0) custom.Value = mhz;
        memory.Value = Array.IndexOf(steps, mem);
        await Apply(mhz, mem);
    }

    // Команда сама ненадолго будит карту, это не повод менять режим ожидания на активный и обратно.
    void Hold(bool on) { if (asleep) next = on ? DateTime.MaxValue : DateTime.Now.AddSeconds(5); }

    async Task Apply(int mhz, int mem, bool automatic = false)
    {
        if (working) { queued = mhz; queuedMemory = mem; return; }
        if (!automatic) { restorePending = false; resumeAttempts = 0; }
        working = true; Hold(true); tray.ContextMenuStrip.Enabled = false;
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
                if (queued < 0) memory.Value = Array.IndexOf(steps, memoryLimit);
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

    void UpdateStatus()
    {
        bool ok = limit > 0 && !refused && above < 3;
        state.Text = ok ? L.T("Предел ") + limit + L.T(" МГц") : limit > 0 || refused ? L.T("Не действует") : L.T("Без ограничений");
        state.ToolTip = ok ? L.T("Ограничение применено драйвером") : refused ? L.T("Ограничение отклонено драйвером") :
            limit > 0 ? L.T("Установлен предел ") + limit + L.T(" МГц, фактическая частота ядра ") + clock.ToString("0") + L.T(" МГц") : L.T("Ограничение частоты не установлено");
        if (memoryLimit > 0) state.ToolTip += "\nVRAM: " + memoryLimit + L.T(" МГц");
        bool broken = !ok && (limit > 0 || refused);
        F<Border>("Presets").ToolTip = state.ToolTip;
        state.SetResourceReference(TextBlock.ForegroundProperty, broken ? "Bad" : "Accent");
        F<StackPanel>("Power").Visibility = found ? Visibility.Visible : Visibility.Collapsed;
        F<TextBlock>("PowerIco").Text = asleep ? "\uE708" : "\uEA3B"; F<TextBlock>("PowerIco").FontSize = asleep ? 11 : 7;
        string status = asleep ? "Режим ожидания" : activity;
        F<TextBlock>("PowerText").Text = L.T(status);
        string color = status == "Перегрев" ? "Bad" : asleep || status == "Простой" ? "Dim" : "Fg";
        F<TextBlock>("PowerText").SetResourceReference(TextBlock.ForegroundProperty,color);
        F<TextBlock>("PowerIco").SetResourceReference(TextBlock.ForegroundProperty,color);
        if (!asleep && status != "Простой" && status != "Перегрев")
            F<TextBlock>("PowerIco").Foreground = status == "Активна" ? Brushes.MediumSeaGreen : Brushes.DarkOrange;
        if (F<Border>("InfoPage").Visibility == Visibility.Visible) ShowInfo();
        F<UniformGrid>("Stats").Visibility = asleep ? Visibility.Hidden : Visibility.Visible;
        F<Border>("Sleep").Visibility = asleep ? Visibility.Visible : Visibility.Collapsed;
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
        bool manual = ok && !isQuiet && !isMid;
        state.Visibility = broken || manual || (ok && requested != limit) ? Visibility.Visible : Visibility.Collapsed;
        if (manual) state.Text = L.T("Вручную") + " · " + limit + L.T(" МГц");
        if (!working && controls.IsEnabled) { quiet.IsChecked = ok && isQuiet; mid.IsChecked = ok && isMid; full.IsChecked = limit == 0 && memoryLimit == 0 && !refused; }
        customCard.SetResourceReference(Border.BorderBrushProperty, manual ? "Accent" : "Line");
        autoText.Text = auto.IsChecked != true ? L.T("Отключено. После перезагрузки ограничение не сохраняется") :
            limit > 0 && !refused ? L.T("В области уведомлений, с пределом частоты ") + limit + L.T(" МГц") : L.T("В области уведомлений");
    }

    void UpdateBoost()
    {
        int st = Sys.BoostState();
        boost.IsChecked = st == 0; boost.IsEnabled = st >= 0;
        boostText.Text = st < 0 ? L.T("Функция Dynamic Boost не обнаружена") :
            st == 0 ? L.T("Функция Dynamic Boost отключена") : L.T("Отключает функцию Dynamic Boost, повышающую предел мощности видеокарты");
    }

    async Task SetBoost(bool disable)
    {
        boosting = true; Hold(true);
        boostText.Text = disable ? L.T("Отключение Dynamic Boost…") : L.T("Включение Dynamic Boost…");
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

    // Состояние питания проверяем часто, это карту не будит. Запрос показателей будит, поэтому
    // спящую карту не трогаем, а простаивающую спрашиваем всё реже, чтобы она могла уснуть.
    async Task Tick()
    {
        // Два одинаковых ответа подряд, иначе надпись мигает, когда карту будят на долю секунды.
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
        ShowPrograms(new List<KeyValuePair<string, string>>());
        UpdateStatus();
    }

    // Программы, которые работают на видеокарте: на главной имена, на отдельной странице ещё и пути.
    void ShowPrograms(List<KeyValuePair<string, string>> p)
    {
        F<TextBlock>("ProcNames").Text = p.Count == 0 ? L.T("Нет активных процессов") : string.Join(", ", p.Select(x => x.Key));
        F<TextBlock>("ProcNone").Visibility = p.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        if (!p.SequenceEqual(programs)) F<ItemsControl>("ProcList").ItemsSource = p;
        programs = p;
    }

    async Task Poll()
    {
        if (busy) return;
        if (Sys.Asleep()) { Rest(); return; }
        busy = true;
        bool shown = win.IsVisible;
        Task<string> q = Task.Run(() => ReadMetrics());
        bool needInfo = adapter.Length == 0;
        string pow = shown || needInfo ? await Task.Run(() => Sys.Smi(needInfo ? "-q" : "-q -d POWER,PIDS")) : "";
        if (needInfo && Field(pow,"Bus Id") != "—")
        {
            adapter = pow;
            pci = Field(pow,"Bus Id");
            slowdown = Num(Field(pow,"GPU Slowdown Temp").Replace(" C",""));
        }
        string csv = await q;
        // On Blackwell the same NVAPI channel reports core temperature.
        string architecture = Field(adapter, "Product Architecture");
        bool canReadHot = architecture == "Pascal" || architecture == "Turing" ||
            architecture == "Ampere" || architecture == "Ada Lovelace" || architecture == "Ada";
        if (shown && (canReadHot || memoryType == "—") && !Sys.Asleep())
        {
            string type = "—";
            hotSpot = await Task.Run(() => Thermal.Read(pci, canReadHot, out type));
            if (type != "—") memoryType = type;
        }
        else hotSpot = double.NaN;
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
        DisplayMetrics(f,p,t,c,u);
        currentMemory = Num(f[4]);
        asleep = false;
        if (shown) ShowPrograms(Sys.Programs(pow));
        pause = u > 0 ? 1.5 : Math.Min(30, Math.Max(4, pause * 2));
        next = DateTime.Now.AddSeconds(shown ? pause : trayMode == 0 ? 60 : Math.Max(5,pause));
        if (!double.IsNaN(c)) { clock = c; above = limit > 0 && c > limit + 20 ? above + 1 : 0; }
        UpdateStatus();
    }

}

static class Program
{
    [STAThread]
    static void Main(string[] a)
    {
        WF.Application.EnableVisualStyles();
        // Окно простое, рисуем процессором: без графического драйвера программа занимает на треть меньше памяти.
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
