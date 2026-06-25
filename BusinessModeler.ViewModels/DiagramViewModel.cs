using BusinessModeler.Core.Enums;
using BusinessModeler.Core.Models;
using BusinessModeler.Core.Services;
using BusinessModeler.ViewModels.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Windows.Media;

namespace BusinessModeler.ViewModels;

public partial class DiagramViewModel : ObservableObject
{
    public ObservableCollection<NodeViewModel> Nodes { get; } = new();

    public ObservableCollection<ConnectorViewModel> Connectors { get; } = new();

    public SelectionManager SelectionManager { get; } = new();

    private readonly IConnectorRoutingService _router = new ConnectorRoutingService();

    private NodeViewModel? _connectorStart;

    public void CancelConnector()
    {
        if (_connectorStart != null)
        {
            _connectorStart.IsConnectorStart = false;
            _connectorStart = null;
        }
    }

    public DiagramViewModel()
    {
        Nodes.Add(new NodeViewModel
        {
            Name = "Процесс 1",
            X = 100,
            Y = 100,
            Diagram = this
        });

        Nodes.Add(new NodeViewModel
        {
            Name = "Процесс 2",
            X = 400,
            Y = 250,
            Diagram = this
        });
    }

    public void RefreshConnectors()
    {
        foreach (var c in Connectors)
        {
            var start = c.From.GetConnectionPoint(
                    c.Model.FromSide,
                    c.Model.FromOffset);

            var end = c.To.GetConnectionPoint(
                    c.Model.ToSide,
                    c.Model.ToOffset);

            var geometry = _router.Build(
                    start.X,
                    start.Y,
                    end.X,
                    end.Y);

            c.SetGeometry(geometry);

            var figure = geometry.Figures.First();

            var lastSegment =
                figure.Segments
                      .OfType<LineSegment>()
                      .Last();

            var previousSegment =
                figure.Segments
                      .OfType<LineSegment>()
                      .Reverse()
                      .Skip(1)
                      .First();

            c.SetArrow(previousSegment.Point, lastSegment.Point);
        }
    }

    public void BeginConnector(NodeViewModel node)
    {
        if (_connectorStart != null)
            _connectorStart.IsConnectorStart = false;

        _connectorStart = node;

        node.IsConnectorStart = true;
    }

    public bool HasConnectorStart()
    {
        return _connectorStart != null;
    }

    private ConnectorSide GetBestSide(
    NodeViewModel from,
    NodeViewModel to)
    {
        double dx =
            (to.X + to.Width / 2) -
            (from.X + from.Width / 2);

        double dy =
            (to.Y + to.Height / 2) -
            (from.Y + from.Height / 2);

        if (Math.Abs(dx) > Math.Abs(dy))
        {
            return dx > 0
                ? ConnectorSide.Right
                : ConnectorSide.Left;
        }

        return dy > 0
            ? ConnectorSide.Bottom
            : ConnectorSide.Top;
    }

    private ConnectorSide GetOppositeSide(
    ConnectorSide side)
    {
        return side switch
        {
            ConnectorSide.Left => ConnectorSide.Right,
            ConnectorSide.Right => ConnectorSide.Left,
            ConnectorSide.Top => ConnectorSide.Bottom,
            ConnectorSide.Bottom => ConnectorSide.Top,
            _ => ConnectorSide.Right
        };
    }

    public void FinishConnector(NodeViewModel node)
    {
        if (_connectorStart == null)
            return;

        if (_connectorStart == node)
            return;

        var fromSide =
    GetBestSide(
        _connectorStart,
        node);

        var toSide =
            GetOppositeSide(fromSide);

        var connector = new Connector
        {
            FromNodeId = _connectorStart.Id,
            ToNodeId = node.Id,

            Type = ConnectorType.Flow,

            FromSide = fromSide,
            ToSide = toSide,

            FromOffset =
                fromSide == ConnectorSide.Left ||
                fromSide == ConnectorSide.Right
                    ? _connectorStart.Height / 2
                    : _connectorStart.Width / 2,

            ToOffset =
                toSide == ConnectorSide.Left ||
                toSide == ConnectorSide.Right
                    ? node.Height / 2
                    : node.Width / 2
        };

        Connectors.Add(
            new ConnectorViewModel(
                connector,
                _connectorStart,
                node));

        RefreshConnectors();

        _connectorStart.IsConnectorStart = false;
        _connectorStart = null;
    }

    [RelayCommand]
    private void AddNode()
    {
        Nodes.Add(new NodeViewModel
        {
            Name = $"Блок {Nodes.Count + 1}",
            X = 200,
            Y = 200,
            Diagram = this
        });
    }

    [RelayCommand]
    private void DeleteSelected()
    {
        var nodes = SelectionManager.SelectedNodes.ToList();

        foreach (var node in nodes)
        {
            Nodes.Remove(node);
        }

        SelectionManager.Clear();
    }

    [RelayCommand]
    private void SelectAll()
    {
        SelectionManager.Clear();

        foreach (var node in Nodes)
        {
            SelectionManager.Add(node);
        }
    }

    [RelayCommand]
    private void SelectTool()
    {
        CurrentTool = EditorTool.Selection;
    }

    [RelayCommand]
    private void ConnectorTool()
    {
        CurrentTool = EditorTool.Connector;
    }

    [RelayCommand]
    private void TextTool()
    {
        CurrentTool = EditorTool.Text;
    }

    [ObservableProperty]
    private double selectionX;

    [ObservableProperty]
    private double selectionY;

    [ObservableProperty]
    private double selectionWidth;

    [ObservableProperty]
    private double selectionHeight;

    [ObservableProperty]
    private EditorTool currentTool = EditorTool.Selection;
}