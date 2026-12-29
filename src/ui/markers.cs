using System;
using System.Windows;
using System.Windows.Controls;

partial class Ui
{
    void DrawMarks(string prefix)
    {
        var slider = F<Slider>(prefix + "Custom");
        var canvas = F<Canvas>(prefix + "Markers");
        canvas.Children.Clear();
        slider.ToolTip = null;
        if (slider.ActualWidth < 40 || slider.Maximum <= slider.Minimum) return;
        double half = prefix == "" ? 7 : 5;
        double right = double.NegativeInfinity;
        bool crowded = false;
        string hint = "";
        foreach (bool boost in new[] { false, true })
        {
            int mhz = boost ? BoostClock : BaseClock;
            if (mhz < slider.Minimum || mhz > slider.Maximum) continue;
            double x = slider.Margin.Left + half + (slider.ActualWidth - 2 * half) *
                (mhz - slider.Minimum) / (slider.Maximum - slider.Minimum);
            var tick = new Border { Width = 1.5, Height = 3 };
            tick.SetResourceReference(Border.BackgroundProperty, "Accent");
            Canvas.SetLeft(tick, x - 0.75);
            Canvas.SetTop(tick, -3);
            canvas.Children.Add(tick);
            var label = new TextBlock { Text = (boost ? "Boost " : "Base ") + mhz, FontSize = 9 };
            label.SetResourceReference(TextBlock.ForegroundProperty, "Accent");
            // Шрифт темы нужен до измерения
            canvas.Children.Add(label);
            label.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            double available = slider.ActualWidth + slider.Margin.Left + slider.Margin.Right;
            // Раздвигаем подписи, риски остаются на месте
            double offset = BaseClock >= slider.Minimum && BoostClock <= slider.Maximum && BoostClock > 0
                ? (boost ? 4 : -4) : 0;
            double left = Math.Max(2, Math.Min(available - label.DesiredSize.Width - 2, x + offset - label.DesiredSize.Width / 2));
            crowded |= left < right + 4 || label.DesiredSize.Width > available - 4;
            right = left + label.DesiredSize.Width;
            Canvas.SetLeft(label, left);
            Canvas.SetTop(label, 0);
            hint += (hint.Length > 0 ? "    " : "") + label.Text + " MHz";
        }
        if (crowded)
            foreach (UIElement child in canvas.Children)
                if (child is TextBlock) child.Visibility = Visibility.Collapsed;
        if (hint.Length > 0) slider.ToolTip = hint;
    }
}
