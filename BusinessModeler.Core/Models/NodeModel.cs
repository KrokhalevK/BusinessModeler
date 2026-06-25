using BusinessModeler.Core.Enums;

namespace BusinessModeler.Core.Models;

public class NodeModel
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Name { get; set; } = "Новый блок";

    public double X { get; set; }

    public double Y { get; set; }

    public double Width { get; set; } = 160;

    public double Height { get; set; } = 80;

    public NodeType Type { get; set; }
}