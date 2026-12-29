using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

// Таблица датчиков и строки, общие для всех тем
partial class Ui
{
    // 0 модерн, 1 классическая
    readonly TextBlock[][,] cells = { new TextBlock[9, 5], new TextBlock[9, 5] };
    readonly string[] rowTips = new string[8];
    // Порядок строк
    static readonly int[] Rows = { iTemp, iHot, iPower, iLoad, iCore, iMemory, iBus, iVram };

    void SetupTable(int kind, Grid table)
    {
        bool modern = kind == 0;
        for (int i = 0; i < 5; i++) table.ColumnDefinitions.Add(new ColumnDefinition { Width = i == 0 ? new GridLength(modern ? 124 : 112) : new GridLength(modern ? i == 1 ? 52 : i == 4 ? 60 : 46 : i == 1 ? 50 : 44, GridUnitType.Star) });
        for (int r = 0; r < 9; r++)
        {
            table.RowDefinitions.Add(r == 0 ? new RowDefinition { Height = modern ? GridLength.Auto : new GridLength(25) } : new RowDefinition { MinHeight = modern ? 21.25 : 23 });
            if (modern)
            {
                Border line = new Border { BorderThickness = new Thickness(0, 1, 0, 0) };
                if (r == 0) line.Style = (Style)win.Resources["TableHead"]; else line.SetResourceReference(Border.BorderBrushProperty, "Line");
                Grid.SetRow(line, r); Grid.SetColumnSpan(line, 5);
                table.Children.Add(line);
            }
            for (int i = 0; i < 5; i++)
            {
                TextBlock t = cells[kind][r, i] = new TextBlock { VerticalAlignment = VerticalAlignment.Center, TextAlignment = i == 0 ? TextAlignment.Left : modern ? TextAlignment.Right : TextAlignment.Center,
                    Margin = modern ? new Thickness(i == 0 ? 14 : 0, 0, i == 4 ? 14 : 0, 0) : new Thickness(i == 0 ? 8 : 0, 0, 0, 0) };
                if (modern && r == 0) t.FontSize = 12;
                if (modern && (r == 0 || i > 1)) t.SetResourceReference(TextBlock.ForegroundProperty, "Dim");
                if (modern && r > 0 && i == 1) t.FontWeight = FontWeights.SemiBold;
                UIElement place = !modern && r == 0 && i > 0 ? (UIElement)new Border { Style = (Style)win.Resources["cHead"], Child = t } : t;
                Grid.SetRow(place, r); Grid.SetColumn(place, i);
                table.Children.Add(place);
            }
        }
        texts.Add(delegate
        {
            string[] head = { "Датчик", "Сейчас", "Мин.", "Сред.", "Макс." };
            for (int i = 0; i < 5; i++) cells[kind][0, i].Text = L.T(head[i]);
        });
    }

    void ShowTable()
    {
        string gib = L.T("ГиБ");
        string[] names = { L.T("Ядро, МГц"), L.T("Память, МГц"), L.T("Загрузка GPU, %"), L.T("Шина VRAM, %"), double.IsNaN(total) ? "VRAM, " + gib : L.T("VRAM из ") + (total / 1024).ToString("0.#") + " " + gib, "GPU, °C", "Hot Spot, °C", L.T("Мощность, Вт") };
        foreach (TextBlock[,] table in cells)
        {
            for (int r = 0; r < Rows.Length; r++)
            {
                int i = Rows[r];
                string[] row = { names[i], Now(i), Cell(stats[i].Min, i), Cell(stats[i].Mean, i), Cell(stats[i].Max, i) };
                for (int c = 0; c < 5; c++) { table[r + 1, c].Text = row[c]; table[r + 1, c].ToolTip = rowTips[i]; }
            }
            table[Array.IndexOf(Rows, iTemp) + 1, 1].SetResourceReference(TextBlock.ForegroundProperty, !asleep && now[iTemp] >= HotLine ? "Bad" : "Fg");
        }
        ShowSummary(); ShowState();
        F<TextBlock>("Watts").Text = F<TextBlock>("cWatts").Text = !asleep && watts > 0 ? Fmt(watts, L.T("Вт")) : "—";
    }
    // Блок видеокарты, одинаковый во всех темах
    void ShowSummary()
    {
        bool live = found && Source != "—";
        foreach (string prefix in new[] { "", "c" })
        {
            F<HeaderedContentControl>(prefix + "Gpu").Header = found ? Sys.Gpu.Replace(" Laptop GPU", "") : "NVIDIA";
            F<TextBlock>(prefix + "Temp").Text = live ? Fmt(currentTemp, "°C") : "—";
            F<TextBlock>(prefix + "HotSpot").Text = live ? Fmt(hotSpot, "°C") : "—";
            F<TextBlock>(prefix + "Live").Text = live ? Fmt(currentPower, L.T("Вт")) : "—";
            F<TextBlock>(prefix + "CoreNow").Text = live ? Fmt(now[iCore], L.T("МГц")) : "—";
            F<TextBlock>(prefix + "MemoryNow").Text = live ? Fmt(now[iMemory], L.T("МГц")) : "—";
        }
    }
    // Состояние видеокарты во всех темах
    void ShowState()
    {
        bool known = found && (asleep || Source != "—"), lost = !found && initialized;
        bool hot = !asleep && activity == "Перегрев", rest = asleep || activity == "Простой";
        string text = known ? L.T(asleep ? "Режим ожидания" : activity) : lost ? L.T("Не обнаружена") : "—";
        string color = lost || known && hot ? "Bad" : !known || rest ? "Dim" : "Fg";
        foreach (string prefix in new[] { "", "c" })
        {
            TextBlock ico = F<TextBlock>(prefix + "PowerIco"), label = F<TextBlock>(prefix + "PowerText");
            ico.Visibility = Show(known); ico.Text = asleep ? "\uE708" : "\uEA3B"; ico.FontSize = asleep ? 11 : 7;
            label.Text = text;
            label.SetResourceReference(TextBlock.ForegroundProperty, color);
            if (color == "Fg") ico.Foreground = Brushes.MediumSeaGreen; else ico.SetResourceReference(TextBlock.ForegroundProperty, color);
        }
    }
    string Now(int i) { return Cell(asleep ? double.NaN : now[i], i); }

    // Полоска внизу окна
    void ShowBar()
    {
        string name = found ? Sys.Gpu.Replace("NVIDIA ", "").Replace(" Laptop GPU", "").Replace(" with Max-Q Design", "").Replace(" Generation", "") : "—";
        F<TextBlock>("BarRam").Text = L.T("ОЗУ") + " " + Fmt(Machine.Ram, L.T("ГБ"));
        F<TextBlock>("BarGpu").Text = name + (found && !double.IsNaN(total) ? " · " + Fmt(total / 1024, L.T("ГБ")) : "");
        F<TextBlock>("BarPower").Text = Machine.Supply();
    }
}
