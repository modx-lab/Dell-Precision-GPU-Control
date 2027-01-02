using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;

partial class Ui
{
    sealed class Reading
    {
        public DateTime Time;
        public double[] Values;
    }

    readonly Queue<Reading> history = new Queue<Reading>();
    readonly int[] graphSensors = { iTemp, iPower, iCore, iLoad };
    readonly Line[] cursors = new Line[4];
    readonly DispatcherTimer graphTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
    Func<DateTime> graphClock = () => DateTime.UtcNow;
    readonly Path[] traces = new Path[4];
    readonly Size[] plotSizes = new Size[4];
    readonly double[] plotTops = new double[4];
    readonly List<Reading> visibleReadings = new List<Reading>();
    Reading selectedReading;
    DateTime graphEnd, lastSampleTime;
    int graphSeconds = 60;
    const double LabelWidth = 42;

    void SetupGraphs()
    {
        F<Button>("Graphs").Click += delegate { ShowPage("GraphPage"); };
        F<Button>("BackGraphs").Click += delegate { ShowPage(null); };
        foreach (int minutes in new[] { 1, 5, 15 })
        {
            int seconds = minutes * 60;
            F<RadioButton>("Span" + minutes).Checked += delegate { graphSeconds = seconds; DrawGraphs(graphClock()); };
        }
        for (int i = 0; i < graphSensors.Length; i++)
        {
            Canvas plot = F<Canvas>("Plot" + i);
            cursors[i] = new Line { IsHitTestVisible = false, Visibility = Visibility.Hidden };
            cursors[i].SetResourceReference(Shape.StrokeProperty, "Dim");
            plot.MouseMove += delegate { InspectGraphs(plot); };
            plot.MouseLeave += delegate { GraphValues(visibleReadings.LastOrDefault(), false); };
        }
        Border view = F<Border>("GraphPage");
        graphTimer.Tick += delegate { DrawGraphs(graphClock()); };
        view.IsVisibleChanged += delegate
        {
            graphTimer.IsEnabled = view.IsVisible;
            if (view.IsVisible) DrawGraphs(graphClock());
        };
        view.SizeChanged += delegate { if (view.IsVisible) DrawGraphs(graphClock()); };
    }

    // Используем готовые показания. null обозначает сон или потерю связи.
    void RecordSample(double[] values)
    {
        DateTime time = graphClock();
        if (history.Count > 0 && time < lastSampleTime) history.Clear();
        lastSampleTime = time;
        TrimHistory(time);
        history.Enqueue(new Reading { Time = time, Values = values });
    }

    void TrimHistory(DateTime time)
    {
        DateTime start = time.AddMinutes(-15);
        while (history.Count > 0 && history.Peek().Time < start) history.Dequeue();
    }

    void DrawGraphs(DateTime time)
    {
        graphEnd = time;
        TrimHistory(time);
        DateTime start = time.AddSeconds(-graphSeconds);
        F<TextBlock>("GraphStart").Text = start.ToLocalTime().ToString("HH:mm:ss");
        F<TextBlock>("GraphEnd").Text = time.ToLocalTime().ToString("HH:mm:ss");
        visibleReadings.Clear();
        foreach (Reading reading in history)
            if (reading.Time >= start && reading.Time <= time) visibleReadings.Add(reading);
        selectedReading = null;
        Canvas hovered = null;
        for (int i = 0; i < graphSensors.Length; i++)
        {
            Canvas plot = F<Canvas>("Plot" + i);
            if (plot.IsMouseOver) hovered = plot;
            DrawPlot(plot, i, visibleReadings);
        }
        if (hovered != null) InspectGraphs(hovered);
        else GraphValues(visibleReadings.LastOrDefault(), false);
    }

    void DrawPlot(Canvas plot, int index, List<Reading> data)
    {
        double width = plot.ActualWidth - LabelWidth - 2, height = plot.ActualHeight - 18;
        if (width <= 0 || height <= 0) return;
        int sensor = graphSensors[index];
        double step = sensor == iCore ? 500 : sensor == iPower ? 10 : 20;
        double top = sensor == iPower ? 40 : sensor == iCore ? 1500 : 100;
        foreach (Reading r in data)
            if (r.Values != null && r.Values[sensor] > top) top = Math.Ceiling(r.Values[sensor] / step) * step;

        if (traces[index] == null || plotSizes[index] != plot.RenderSize || plotTops[index] != top)
            SetupPlot(plot, index, width, height, top);

        var trace = new StreamGeometry();
        using (StreamGeometryContext pen = trace.Open())
        {
            DateTime previous = DateTime.MinValue;
            foreach (Reading r in data)
            {
                if (r.Values == null || double.IsNaN(r.Values[sensor])) { previous = DateTime.MinValue; continue; }
                double x = LabelWidth + width * (1 - (graphEnd - r.Time).TotalSeconds / graphSeconds);
                double y = 9 + height * (1 - r.Values[sensor] / top);
                if ((r.Time - previous).TotalSeconds > 70)
                    pen.BeginFigure(new Point(x - 1, y), false, false);
                pen.LineTo(new Point(x, y), true, false);
                previous = r.Time;
            }
        }
        trace.Freeze();
        traces[index].Data = trace;
    }

    void SetupPlot(Canvas plot, int index, double width, double height, double top)
    {
        plot.Children.Clear();
        plotSizes[index] = plot.RenderSize;
        plotTops[index] = top;
        for (int j = 0; j <= 4; j++)
        {
            double y = 9 + height * j / 4;
            var grid = new Line { X1 = LabelWidth, X2 = LabelWidth + width, Y1 = y, Y2 = y };
            grid.SetResourceReference(Shape.StrokeProperty, "Line");
            plot.Children.Add(grid);
            if (j % 2 == 1) continue;
            var label = new TextBlock { Text = (top * (4 - j) / 4).ToString("0"), FontSize = 11, Width = LabelWidth - 8, TextAlignment = TextAlignment.Right };
            label.SetResourceReference(TextBlock.ForegroundProperty, "Dim");
            Canvas.SetTop(label, y - 8);
            plot.Children.Add(label);
        }

        var line = new Path { StrokeThickness = 2, StrokeLineJoin = PenLineJoin.Round, StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round };
        line.SetResourceReference(Shape.StrokeProperty, "Accent");
        traces[index] = line;
        plot.Children.Add(line);
        cursors[index].Y1 = 9;
        cursors[index].Y2 = 9 + height;
        plot.Children.Add(cursors[index]);
    }

    void InspectGraphs(Canvas plot)
    {
        double width = plot.ActualWidth - LabelWidth - 2;
        if (width <= 0) return;
        double fraction = (Mouse.GetPosition(plot).X - LabelWidth) / width;
        if (fraction < 0 || fraction > 1) { GraphValues(visibleReadings.LastOrDefault(), false); return; }
        DateTime target = graphEnd.AddSeconds((fraction - 1) * graphSeconds);
        Reading nearest = null;
        double distance = Math.Max(2, graphSeconds * 6 / width);
        // Два ближайших к указателю замера в отсортированном видимом диапазоне.
        int left = 0, right = visibleReadings.Count;
        while (left < right)
        {
            int mid = left + (right - left) / 2;
            if (visibleReadings[mid].Time < target) left = mid + 1;
            else right = mid;
        }
        for (int i = Math.Max(0, left - 1); i <= left && i < visibleReadings.Count; i++)
        {
            Reading r = visibleReadings[i];
            double delta = Math.Abs((r.Time - target).TotalSeconds);
            if (delta <= distance) { nearest = r; distance = delta; }
        }
        if (nearest != null && nearest == selectedReading) return;
        GraphValues(nearest ?? new Reading { Time = target }, true);
    }

    void GraphValues(Reading reading, bool inspect)
    {
        selectedReading = inspect ? reading : null;
        string[] units = { "°C", L.T("W"), L.T("MHz"), "%" };
        F<TextBlock>("GraphTime").Text = inspect ? reading.Time.ToLocalTime().ToString("HH:mm:ss") : "";
        for (int i = 0; i < graphSensors.Length; i++)
        {
            int sensor = graphSensors[i];
            double value = reading == null || reading.Values == null ? double.NaN : reading.Values[sensor];
            F<TextBlock>("GraphValue" + i).Text = double.IsNaN(value) ? "—" : Cell(value, sensor) + " " + units[i];
            Line cursor = cursors[i];
            cursor.Visibility = inspect ? Visibility.Visible : Visibility.Hidden;
            if (inspect)
            {
                double width = F<Canvas>("Plot" + i).ActualWidth - LabelWidth - 2;
                cursor.X1 = cursor.X2 = LabelWidth + width * (1 - (graphEnd - reading.Time).TotalSeconds / graphSeconds);
            }
        }
    }
}
