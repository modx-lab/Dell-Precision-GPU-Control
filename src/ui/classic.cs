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

    void ClassicSummary()
    {
        bool live = found && Source != "—";
        F<TextBlock>("cTemp").Text = live ? Fmt(currentTemp, "°C") : "—";
        F<TextBlock>("cHotSpot").Text = live ? Fmt(hotSpot, "°C") : "—";
        F<TextBlock>("cLive").Text = live ? Fmt(currentPower, L.T("Вт")) : "—";
        F<TextBlock>("cCoreNow").Text = live ? Fmt(now[iCore], L.T("МГц")) : "—";
        F<TextBlock>("cMemoryNow").Text = live ? Fmt(now[iMemory], L.T("МГц")) : "—";
    }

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


        texts.Add(delegate
        {
            F<RadioButton>("cFull").Tag = L.T("без предела");
            F<RadioButton>("cHand").Tag = L.T("свой предел");
            F<RadioButton>("cQuiet").Tag = fQuiet.ToString(); F<RadioButton>("cMid").Tag = fMid.ToString();
        });
    }

    // Один или два столбца
    void ClassicForm(bool narrow)
    {
        Columns("cMain", narrow, 292, 12, true);
        double gap = narrow ? 12 : 0;
        Place("cLeft", narrow ? 1 : 0, 0, gap); Place("cRight", 0, narrow ? 0 : 2, 0);
        Profiles("c", narrow);
        // Высота окна как в теме «Модерн»
        F<RowDefinition>("cTop").MinHeight = narrow ? 0 : F<StackPanel>("MemoryRow").Visibility == Visibility.Visible ? 433.7 : 390;
        F<DockPanel>("cProcBox").Height = 29 + 25 * 3;
        F<Grid>("cRight").MinHeight = narrow ? 420 : 0;
        F<StackPanel>("cLogo").Visibility = Show(!narrow);
        win.Resources["cProcName"] = narrow ? new GridLength(1, GridUnitType.Star) : new GridLength(106);
        win.Resources["cProcDir"] = narrow ? new GridLength(0) : new GridLength(1, GridUnitType.Star);
    }
}
