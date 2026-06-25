using CommunityToolkit.Mvvm.ComponentModel;
using System.Windows;

namespace BusinessModeler.ViewModels;

public partial class NodeViewModel : ObservableObject
{
    [ObservableProperty]
    private Guid id = Guid.NewGuid();

    [ObservableProperty]
    private string name = "Блок";

    [ObservableProperty]
    private double x;

    [ObservableProperty]
    private double y;

    [ObservableProperty]
    private double width = 160;

    [ObservableProperty]
    private double height = 80;

    [ObservableProperty]
    private bool isSelected;

    [ObservableProperty]
    private bool isConnectorStart;

    public DiagramViewModel? Diagram { get; set; }

    partial void OnXChanged(double value)
    {
        Diagram?.RefreshConnectors();
    }

    partial void OnYChanged(double value)
    {
        Diagram?.RefreshConnectors();
    }

    public Point GetConnectionPoint(
    BusinessModeler.Core.Enums.ConnectorSide side,
    double offset)
    {
        return side switch
        {
            BusinessModeler.Core.Enums.ConnectorSide.Left =>
                new Point(X, Y + offset),

            BusinessModeler.Core.Enums.ConnectorSide.Right =>
                new Point(X + Width, Y + offset),

            BusinessModeler.Core.Enums.ConnectorSide.Top =>
                new Point(X + offset, Y),

            BusinessModeler.Core.Enums.ConnectorSide.Bottom =>
                new Point(X + offset, Y + Height),

            _ => new Point(X, Y)
        };
    }
}