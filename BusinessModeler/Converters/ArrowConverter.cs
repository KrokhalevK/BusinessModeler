using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace BusinessModeler.Converters;

public class ArrowConverter : IMultiValueConverter
{
    public object Convert(
        object[] values,
        Type targetType,
        object parameter,
        CultureInfo culture)
    {
        if (values.Length != 2)
            return new PointCollection();

        if (values[0] is not Point from)
            return new PointCollection();

        if (values[1] is not Point to)
            return new PointCollection();

        var angle =
            Math.Atan2(
                to.Y - from.Y,
                to.X - from.X);

        const double size = 10;

        var p1 = to;

        var p2 = new Point(
            to.X - size * Math.Cos(angle - Math.PI / 6),
            to.Y - size * Math.Sin(angle - Math.PI / 6));

        var p3 = new Point(
            to.X - size * Math.Cos(angle + Math.PI / 6),
            to.Y - size * Math.Sin(angle + Math.PI / 6));

        return new PointCollection
        {
            p1,
            p2,
            p3
        };
    }

    public object[] ConvertBack(
        object value,
        Type[] targetTypes,
        object parameter,
        CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}