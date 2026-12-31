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
            string[] head = { "Sensor", "Now", "Min", "Avg", "Max" };
            for (int i = 0; i < 5; i++) cells[kind][0, i].Text = L.T(head[i]);
        });
    }

    void ShowTable()
    {
        string gib = L.T("GiB");
        string[] names = { L.T("Core, MHz"), L.T("Memory, MHz"), L.T("GPU load, %"), L.T("VRAM bus, %"), double.IsNaN(total) ? "VRAM, " + gib : L.T("VRAM of ") + (total / 1024).ToString("0.#") + " " + gib, "GPU, °C", "Hot Spot, °C", L.T("Power draw, W") };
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
        F<TextBlock>("Watts").Text = F<TextBlock>("cWatts").Text = !asleep && watts > 0 ? Fmt(watts, L.T("W")) : "—";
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
            F<TextBlock>(prefix + "Live").Text = live ? Fmt(currentPower, L.T("W")) : "—";
            F<TextBlock>(prefix + "CoreNow").Text = live ? Fmt(now[iCore], L.T("MHz")) : "—";
            F<TextBlock>(prefix + "MemoryNow").Text = live ? Fmt(now[iMemory], L.T("MHz")) : "—";
        }
    }
    bool Known { get { return found && (asleep || Source != "—"); } }
    string State { get { return Known ? L.T(asleep ? "Standby" : activity) : !found && initialized ? L.T("Not detected") : "—"; } }
    string GpuName { get { return found ? Sys.Gpu.Replace("NVIDIA ", "").Replace(" Laptop GPU", "").Replace(" with Max-Q Design", "").Replace(" Generation", "") : "—"; } }

    // Состояние видеокарты во всех темах
    void ShowState()
    {
        bool known = Known, lost = !found && initialized;
        bool hot = !asleep && activity == "Thermal throttling", rest = asleep || activity == "Idle";
        string color = lost || known && hot ? "Bad" : !known || rest ? "Dim" : "Fg";
        foreach (string prefix in new[] { "", "c" })
        {
            TextBlock ico = F<TextBlock>(prefix + "PowerIco"), label = F<TextBlock>(prefix + "PowerText");
            ico.Visibility = Show(known); ico.Text = asleep ? "\uE708" : "\uEA3B"; ico.FontSize = asleep ? 11 : 7;
            label.Text = State;
            label.SetResourceReference(TextBlock.ForegroundProperty, color);
            if (color == "Fg") ico.Foreground = Brushes.MediumSeaGreen; else ico.SetResourceReference(TextBlock.ForegroundProperty, color);
        }
    }
    string Now(int i) { return Cell(Source == "—" ? double.NaN : now[i], i); }

    // Полоска внизу окна
    void ShowBar()
    {
        F<TextBlock>("BarRam").Text = L.T("RAM") + " " + Fmt(Machine.Ram, L.T("GB"));
        F<TextBlock>("BarGpu").Text = GpuName + (found && !double.IsNaN(total) ? " · " + Fmt(total / 1024, L.T("GB")) : "");
        F<TextBlock>("BarPower").Text = Machine.Supply();
    }
}
