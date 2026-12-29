using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

// Карточки «О программе»: если места мало, прокрутка внутри самых высоких
sealed class Cards : Panel
{
    public bool Narrow;
    const double Gap = 12;
    UIElement Logo { get { return InternalChildren[0]; } }
    UIElement[] Column { get { return InternalChildren.Cast<UIElement>().Skip(1).Take(Narrow ? 3 : 2).ToArray(); } }
    double Left(double width) { return Narrow ? width : (width - Gap) * 0.82 / 1.82; }

    static double Fill(UIElement[] cards, double width, double height)
    {
        foreach (UIElement card in cards) card.Measure(new Size(width, double.PositiveInfinity));
        double gaps = Gap * (cards.Length - 1), room = Math.Max(0, height - gaps);
        if (cards.Sum(c => c.DesiredSize.Height) > room)
        {
            int count = cards.Length;
            foreach (UIElement card in cards.OrderBy(c => c.DesiredSize.Height).ToArray())
            {
                double part = Math.Min(card.DesiredSize.Height, Math.Floor(room / count--));
                card.Measure(new Size(width, part));
                room -= part;
            }
        }
        return cards.Sum(c => c.DesiredSize.Height) + gaps;
    }

    protected override Size MeasureOverride(Size size)
    {
        double left = Left(size.Width), height = Fill(Column, left, size.Height);
        if (Narrow) { Logo.Measure(new Size()); return new Size(size.Width, Math.Min(height, size.Height)); }
        // Логотип уступает место данным
        Logo.Measure(new Size(left, double.PositiveInfinity));
        if (height + Logo.DesiredSize.Height > size.Height) Logo.Measure(new Size());
        height += Logo.DesiredSize.Height;
        double right = Fill(new[] { InternalChildren[3] }, size.Width - left - Gap, size.Height);
        return new Size(size.Width, Math.Min(Math.Max(height, right), size.Height));
    }

    protected override Size ArrangeOverride(Size size)
    {
        double left = Left(size.Width), top = Logo.DesiredSize.Height;
        Logo.Arrange(new Rect(0, 0, left, top));
        UIElement last = Column.Last();
        foreach (UIElement card in Column)
        {
            double height = !Narrow && card == last ? Math.Max(0, size.Height - top) : card.DesiredSize.Height;
            card.Arrange(new Rect(0, top, left, height));
            top += height + Gap;
        }
        if (!Narrow) InternalChildren[3].Arrange(new Rect(left + Gap, 0, size.Width - left - Gap, size.Height));
        return size;
    }
}
