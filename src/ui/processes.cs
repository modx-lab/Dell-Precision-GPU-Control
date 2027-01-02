using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

partial class Ui
{
    static readonly string[] ProcessKeys = { "ProcName", "ProcPid", "ProcGpu", "ProcVram", "ProcDir" };
    static readonly double[] ProcessMinimum = { 76, 44, 54, 78, 68 };
    readonly double[][] processWidths = new double[4][];

    static string ProcessText(Proc row)
    {
        return L.T("Process") + ": " + row.Name + "\r\nPID: " + row.Id +
            "\r\nGPU: " + row.Gpu + (row.Gpu == "—" ? "" : " %") +
            "\r\n" + L.T("VRAM, MiB") + ": " + row.Vram +
            "\r\n" + L.T("File path") + ": " + row.Path;
    }

    void ProcessMenu(object sender, MouseButtonEventArgs e)
    {
        var list = (ItemsControl)sender;
        var item = ItemsControl.ContainerFromElement(list, e.OriginalSource as DependencyObject) as FrameworkElement;
        var row = item == null ? null : item.DataContext as Proc;
        if (row == null) return;

        // Снимок на момент клика: при следующем опросе процесс может исчезнуть.
        string text = ProcessText(row);
        var copy = new MenuItem { Header = L.T("Copy process details") };
        copy.Click += delegate
        {
            try { Clipboard.SetText(text); }
            catch (System.Runtime.InteropServices.ExternalException) { MessageBox.Show(win, L.T("Clipboard busy"), "Dell Precision GPU Control"); }
        };
        var menu = new ContextMenu { PlacementTarget = item, Placement = PlacementMode.MousePoint };
        menu.Items.Add(copy);
        menu.IsOpen = true;
        e.Handled = true;
    }

    void SetupProcesses(string prefix)
    {
        var header = F<Grid>(prefix + "ProcHeader");
        F<ItemsControl>(prefix + "ProcList").PreviewMouseRightButtonUp += ProcessMenu;
        for (int i = 0; i < 4; i++)
        {
            var grip = new Thumb { Style = (Style)win.Resources["ColumnGrip"] };
            Grid.SetColumn(grip, i);
            header.Children.Add(grip);
            grip.DragDelta += delegate(object sender, DragDeltaEventArgs e)
            {
                ResizeProcessColumns(header, prefix, Grid.GetColumn(grip), e.HorizontalChange);
            };
            grip.PreviewMouseLeftButtonDown += delegate(object sender, MouseButtonEventArgs e)
            {
                if (e.ClickCount != 2) return;
                bool narrow = header.ColumnDefinitions[4].Width.Value == 0;
                processWidths[ProcessLayout(prefix, narrow)] = null;
                ProcessColumns(prefix, narrow);
                e.Handled = true;
            };
        }
    }

    static int ProcessLayout(string prefix, bool narrow)
    {
        return (prefix == "" ? 0 : 2) + (narrow ? 1 : 0);
    }

    void ProcessColumns(string prefix, bool narrow)
    {
        double[] sizes = processWidths[ProcessLayout(prefix, narrow)];
        double[] defaults = prefix == "" ? new double[] { 106, 50, 62, 90, 0 } : new double[] { 106, 52, 58, 82, 0 };
        for (int i = 0; i < ProcessKeys.Length; i++)
        {
            GridLength width = i == 4 && narrow ? new GridLength(0) :
                sizes != null ? new GridLength(sizes[i], GridUnitType.Star) :
                i == (narrow ? 0 : 4) ? new GridLength(1, GridUnitType.Star) : new GridLength(defaults[i]);
            string key = prefix + ProcessKeys[i];
            if (!width.Equals(win.Resources[key])) win.Resources[key] = width;
        }
        var header = F<Grid>(prefix + "ProcHeader");
        foreach (UIElement child in header.Children)
            if (child is Thumb && Grid.GetColumn(child) == 3) child.Visibility = Show(!narrow);
    }

    void ResizeProcessColumns(Grid header, string prefix, int edge, double delta)
    {
        var columns = header.ColumnDefinitions;
        bool narrow = columns[4].Width.Value == 0;
        int count = narrow ? 4 : 5;
        if (edge >= count - 1 || Math.Abs(delta) < 0.5) return;
        double[] sizes = new double[count];
        for (int i = 0; i < count; i++) sizes[i] = columns[i].ActualWidth;
        int direction = Math.Sign(delta);
        int grow = direction > 0 ? edge : edge + 1;
        double remaining = Math.Abs(delta);
        for (int i = grow + direction; i >= 0 && i < count && remaining > 0; i += direction)
        {
            double change = Math.Min(remaining, Math.Max(0, sizes[i] - ProcessMinimum[i]));
            sizes[i] -= change;
            sizes[grow] += change;
            remaining -= change;
        }
        if (remaining == Math.Abs(delta)) return;
        processWidths[ProcessLayout(prefix, narrow)] = sizes;
        ProcessColumns(prefix, narrow);
    }
}
