using BusinessModeler.Core.Enums;

namespace BusinessModeler.Core.Models;

public class Connector
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid FromNodeId { get; set; }

    public Guid ToNodeId { get; set; }

    public ConnectorType Type { get; set; }

    public ConnectorSide FromSide { get; set; }

    public ConnectorSide ToSide { get; set; }

    public double FromOffset { get; set; }

    public double ToOffset { get; set; }
}