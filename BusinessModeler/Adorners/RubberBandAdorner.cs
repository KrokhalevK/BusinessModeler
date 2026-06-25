using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;

namespace BusinessModeler.Adorners;

public class RubberBandAdorner : Adorner
{
    private Point _start;
    private Point _end;

    public RubberBandAdorner(UIElement adornedElement, Point start)
        : base(adornedElement)
    {
        _start = start;
        _end = start;

        IsHitTestVisible = false;
    }

    public void Update(Point current)
    {
        _end = current;
        InvalidateVisual();
    }

    protected override void OnRender(DrawingContext dc)
    {
        var rect = new Rect(_start, _end);

        var brush = new SolidColorBrush(Color.FromArgb(40, 0, 120, 215));
        var pen = new Pen(Brushes.DodgerBlue, 1);

        dc.DrawRectangle(brush, pen, rect);
    }
}