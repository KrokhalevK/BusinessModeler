namespace BusinessModeler.Core.Models;

public class ConnectorModel
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid SourceNodeId { get; set; }

    public Guid TargetNodeId { get; set; }
}