using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;

// Классическая (серая) тема
partial class Ui
{
    readonly TextBlock[,] cells = new TextBlock[9, 5];
    readonly string[] rowTips = new string[8];
    bool filling;

    static void Press(ButtonBase b) { b.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent)); }

    // Элемент с Tag нажимает одноимённый элемент современной темы
    void Twins(DependencyObject o)
    {
        ButtonBase b = o as ButtonBase;
        string name = b == null ? null : b.Tag as string;
        ButtonBase twin = name == null ? null : win.FindName(name) as ButtonBase;
        if (twin != null) b.Click += delegate { Press(twin); };
        foreach (object c in LogicalTreeHelper.GetChildren(o)) if (c is DependencyObject) Twins((DependencyObject)c);
    }

    void SetupClassic()
    {
        Twins(F<Grid>("Classic"));
        F<RadioButton>("cQuiet").Click += delegate { SetLimit(fQuiet); };
        F<RadioButton>("cMid").Click += delegate { SetLimit(fMid); };
        F<RadioButton>("cFull").Click += delegate { SetLimit(0); };
        F<RadioButton>("cHand").Click += delegate { picked = true; ShowLimits(); Settle(); };

        Combo("cLang", new[] { "En", "Ru", "Uk" }, new[] { "English", "Русский", "Українська" });
        Combo("cTray", new[] { "Tray0", "Tray1", "Tray2", "Tray3" }, new[] { "Значок", "Температура, °C", "Мощность, Вт", "Загрузка, %" });
        Combo("cBattery", new[] { "Battery0", "Battery1", "Battery2", "Battery3" }, new[] { "Как есть", "Тихий", "Средний", "Стандартный" });

        Grid table = F<Grid>("cTable");
        for (int i = 0; i < 5; i++) table.ColumnDefinitions.Add(new ColumnDefinition { Width = i == 0 ? new GridLength(1, GridUnitType.Star) : new GridLength(i == 1 ? 50 : 44) });
        for (int r = 0; r < 9; r++)
        {
            table.RowDefinitions.Add(new RowDefinition { Height = new GridLength(r == 0 ? 25 : 23) });
            for (int i = 0; i < 5; i++)
            {
                TextBlock t = cells[r, i] = new TextBlock { VerticalAlignment = VerticalAlignment.Center, TextAlignment = i == 0 ? TextAlignment.Left : TextAlignment.Center, Margin = new Thickness(i == 0 ? 8 : 0, 0, 0, 0) };
                UIElement place = r == 0 && i > 0 ? (UIElement)new Border { Style = (Style)win.Resources["cHead"], Child = t } : t;
                Grid.SetRow(place, r); Grid.SetColumn(place, i);
                table.Children.Add(place);
            }
        }
        texts.Add(delegate
        {
            string[] head = { "Датчик", "Сейчас", "Мин.", "Сред.", "Макс." };
            for (int i = 0; i < 5; i++) cells[0, i].Text = L.T(head[i]);
            F<RadioButton>("cFull").Tag = L.T("без предела");
            F<RadioButton>("cHand").Tag = L.T("свой предел");
            F<CheckBox>("cUpdates").ToolTip = L.T("При запуске и затем раз в сутки");
            F<CheckBox>("cRestore").ToolTip = L.T("После сна Windows или сбоя связи с драйвером");
            F<RadioButton>("cQuiet").Tag = fQuiet.ToString(); F<RadioButton>("cMid").Tag = fMid.ToString();
        });
    }

    // Список вместо группы переключателей
    void Combo(string name, string[] radios, string[] labels)
    {
        ComboBox box = F<ComboBox>(name);
        texts.Add(delegate
        {
            filling = true;
            box.ItemsSource = labels.Select(s => L.Has(s) ? L.T(s) : s).ToArray();
            box.SelectedIndex = Array.FindIndex(radios, r => F<RadioButton>(r).IsChecked == true);
            filling = false;
        });
        for (int i = 0; i < radios.Length; i++)
        {
            int n = i;
            F<RadioButton>(radios[i]).Checked += delegate { filling = true; box.SelectedIndex = n; filling = false; };
        }
        box.SelectionChanged += delegate
        {
            if (filling || box.SelectedIndex < 0) return;
            RadioButton twin = F<RadioButton>(radios[box.SelectedIndex]);
            win.Dispatcher.BeginInvoke(new Action(delegate { twin.IsChecked = true; Press(twin); }));
        };
    }

    // Один или два столбца
    void ClassicForm(bool narrow)
    {
        foreach (string name in new[] { "cMain", "cPage", "cInfo" })
        {
            var columns = F<Grid>(name).ColumnDefinitions;
            columns[0].Width = narrow ? new GridLength(1, GridUnitType.Star) : new GridLength(270);
            columns[1].Width = new GridLength(narrow ? 0 : 14);
            columns[2].Width = narrow ? new GridLength(0) : new GridLength(1, GridUnitType.Star);
        }
        Place("cLeft", narrow ? 1 : 0, 0, narrow); Place("cRight", 0, narrow ? 0 : 2, false);
        Place("cLook", 0, 0, false); Place("cOptions", narrow ? 1 : 0, narrow ? 0 : 2, narrow);
        Place("cHost", 0, 0, false); Place("cCard", narrow ? 1 : 0, narrow ? 0 : 2, narrow);
        F<StackPanel>("cLogo").Visibility = Show(!narrow);
        win.Resources["cProcName"] = narrow ? new GridLength(1, GridUnitType.Star) : new GridLength(126);
        win.Resources["cProcDir"] = narrow ? new GridLength(0) : new GridLength(1, GridUnitType.Star);
    }
    void Place(string name, int row, int column, bool gap)
    {
        FrameworkElement e = F<FrameworkElement>(name);
        Grid.SetRow(e, row); Grid.SetColumn(e, column);
        e.Margin = new Thickness(0, gap ? 10 : 0, 0, 0);
    }

    // Полоска внизу окна
    void ShowBar()
    {
        string name = found ? Sys.Gpu.Replace("NVIDIA ", "").Replace(" Laptop GPU", "").Replace(" with Max-Q Design", "").Replace(" Generation", "") : "—";
        F<TextBlock>("BarLaptop").Text = laptop.Text;
        F<TextBlock>("BarRam").Text = L.T("ОЗУ") + " " + Fmt(Machine.Ram, L.T("ГБ"));
        F<TextBlock>("BarGpu").Text = name + (found && !double.IsNaN(total) ? " · " + Fmt(total / 1024, L.T("ГБ")) : "");
        F<TextBlock>("BarPower").Text = Machine.Supply();
    }

    // Порядок строк
    static readonly int[] Rows = { iTemp, iHot, iPower, iLoad, iCore, iMemory, iBus, iVram };

    // Таблица датчиков
    void ShowTable()
    {
        string gib = L.T("ГиБ");
        string[] names = { L.T("Ядро, МГц"), L.T("Память, МГц"), L.T("Загрузка GPU, %"), L.T("Шина VRAM, %"), double.IsNaN(total) ? "VRAM, " + gib : L.T("VRAM из ") + (total / 1024).ToString("0.#") + " " + gib, "GPU, °C", "Hot Spot, °C", L.T("Мощность, Вт") };
        for (int r = 0; r < Rows.Length; r++)
        {
            int i = Rows[r];
            string[] row = { names[i], Cell(asleep ? double.NaN : now[i], i), Cell(stats[i].Min, i), Cell(stats[i].Mean, i), Cell(stats[i].Max, i) };
            for (int c = 0; c < 5; c++) { cells[r + 1, c].Text = row[c]; cells[r + 1, c].ToolTip = rowTips[i]; }
        }
        cells[Array.IndexOf(Rows, iTemp) + 1, 1].SetResourceReference(TextBlock.ForegroundProperty, !asleep && now[iTemp] >= HotLine ? "Bad" : "Fg");
        F<HeaderedContentControl>("cGpu").Header = found ? Sys.Gpu.Replace(" Laptop GPU", "") : "NVIDIA";
        F<TextBlock>("cLive").Text = L.T("Ядро") + " " + Cell(asleep ? double.NaN : now[iCore], iCore) + " · " + L.T("память ") + Cell(asleep ? double.NaN : now[iMemory], iMemory) + (asleep || double.IsNaN(now[iCore]) ? "" : L.T(" МГц"));
        F<TextBlock>("cWatts").Text = !asleep && watts > 0 ? Fmt(watts, L.T("Вт")) : "—";
    }
}
