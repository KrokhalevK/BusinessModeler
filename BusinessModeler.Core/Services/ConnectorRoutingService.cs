using System.Windows;
using System.Windows.Media;


namespace BusinessModeler.Core.Services;

public class ConnectorRoutingService : IConnectorRoutingService
{
    public PathGeometry Build(
    double fromX,
    double fromY,
    double toX,
    double toY)
    {
        var start = new Point(fromX, fromY);
        var end = new Point(toX, toY);

        System.Diagnostics.Debug.WriteLine(
    $"ROUTER START {start.X};{start.Y}");

        System.Diagnostics.Debug.WriteLine(
            $"ROUTER END {end.X};{end.Y}");

        var midX = (start.X + end.X) / 2;

        var figure = new PathFigure
        {
            StartPoint = start,
            Segments = new PathSegmentCollection
        {
            new LineSegment(new Point(midX, start.Y), true),
            new LineSegment(new Point(midX, end.Y), true),
            new LineSegment(end, true)
        }
        };

        foreach (var segment in figure.Segments)
        {
            if (segment is LineSegment line)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"SEGMENT {line.Point.X};{line.Point.Y}");
            }
        }

        return new PathGeometry(new[] { figure });
    }
}