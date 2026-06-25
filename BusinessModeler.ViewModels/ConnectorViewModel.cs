using CommunityToolkit.Mvvm.ComponentModel;
using BusinessModeler.Core.Models;
using System.Windows.Media;
using System.Windows;

namespace BusinessModeler.ViewModels;

public partial class ConnectorViewModel : ObservableObject
{
    public Connector Model { get; }
    public NodeViewModel From { get; }
    public NodeViewModel To { get; }

    public Point ArrowTip { get; private set; }

    public Point ArrowBase { get; private set; }

    public void SetArrow(Point arrowBase, Point arrowTip)
    {
        ArrowBase = arrowBase;
        ArrowTip = arrowTip;

        OnPropertyChanged(nameof(ArrowBase));
        OnPropertyChanged(nameof(ArrowTip));
    }

    public ConnectorViewModel(Connector model, NodeViewModel from, NodeViewModel to)
    {
        Model = model;
        From = from;
        To = to;
    }

    public PathGeometry Geometry { get; private set; } = new();

    public void SetGeometry(PathGeometry geometry)
    {
        Geometry = geometry;
        OnPropertyChanged(nameof(Geometry));
    }
}