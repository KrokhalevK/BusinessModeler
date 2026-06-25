using System.Windows.Media;

namespace BusinessModeler.Core.Services;

public interface IConnectorRoutingService
{
    PathGeometry Build(
        double fromX,
        double fromY,
        double toX,
        double toY);
}