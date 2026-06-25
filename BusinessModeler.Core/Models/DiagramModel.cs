using BusinessModeler.Core.Enums;

namespace BusinessModeler.Core.Models;

public class DiagramModel
{
    public DiagramType DiagramType { get; set; }

    public List<NodeModel> Nodes { get; set; } = [];

    public List<ConnectorModel> Connectors { get; set; } = [];
}