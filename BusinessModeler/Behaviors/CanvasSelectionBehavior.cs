using BusinessModeler.Adorners;
using BusinessModeler.ViewModels;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;

namespace BusinessModeler.Behaviors;

public static class CanvasSelectionBehavior
{
    private static RubberBandAdorner? _adorner;
    private static AdornerLayer? _layer;

    private static Point _startPoint;
    private static bool _isSelecting;

    private static bool _hasMoved;

    public static readonly DependencyProperty IsEnabledProperty =
        DependencyProperty.RegisterAttached(
            "IsEnabled",
            typeof(bool),
            typeof(CanvasSelectionBehavior),
            new PropertyMetadata(false, OnChanged));

    public static bool GetIsEnabled(DependencyObject obj)
        => (bool)obj.GetValue(IsEnabledProperty);

    public static void SetIsEnabled(DependencyObject obj, bool value)
        => obj.SetValue(IsEnabledProperty, value);

    private static void OnChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (d is UIElement ui)
        {
            ui.PreviewMouseLeftButtonDown += MouseDown;
            ui.PreviewMouseMove += MouseMove;
            ui.PreviewMouseLeftButtonUp += MouseUp;
        }
    }

    private static void MouseDown(object sender, MouseButtonEventArgs e)
    {
        if (sender is not UIElement element)
            return;

        if (GetDiagram(sender) is not DiagramViewModel vm)
            return;

        if (e.OriginalSource is DependencyObject src)
        {
            if (IsOverNode(src))
                return;
        }

        bool ctrl =
            Keyboard.Modifiers.HasFlag(ModifierKeys.Control);

        bool shift =
            Keyboard.Modifiers.HasFlag(ModifierKeys.Shift);

        if (!ctrl && !shift)
        {
            vm.SelectionManager.Clear();
        }

        _isSelecting = true;

        _startPoint = e.GetPosition(element);

        _layer = AdornerLayer.GetAdornerLayer(element);

        if (_layer != null)
        {
            _adorner = new RubberBandAdorner(element, _startPoint);
            _layer.Add(_adorner);
        }

        _hasMoved = false;

        element.CaptureMouse();

        e.Handled = true;
    }

    private static void MouseMove(object sender, MouseEventArgs e)
    {
        if (!_isSelecting)
            return;

        if (sender is not UIElement element)
            return;

        var current = e.GetPosition(element);

        if ((current - _startPoint).Length > 3)
        {
            _hasMoved = true;
        }

        _adorner?.Update(current);
    }

    private static void MouseUp(object sender, MouseButtonEventArgs e)
    {
        if (!_isSelecting)
            return;

        if (sender is not UIElement element)
            return;

        if (GetDiagram(sender) is not DiagramViewModel vm)
            return;

        var end = e.GetPosition(element);

        if (!_hasMoved)
{
    _layer?.Remove(_adorner);

    _adorner = null;

    _isSelecting = false;

    element.ReleaseMouseCapture();

    e.Handled = true;

    return;
}

        var rect = new Rect(_startPoint, end);

        bool ctrl = Keyboard.Modifiers.HasFlag(ModifierKeys.Control);
        bool shift = Keyboard.Modifiers.HasFlag(ModifierKeys.Shift);

        var selected = new List<NodeViewModel>();

        foreach (var node in vm.Nodes)
        {
            var nodeRect = new Rect(node.X, node.Y, node.Width, node.Height);

            if (rect.IntersectsWith(nodeRect))
            {
                selected.Add(node);
            }
        }

        if (!ctrl && !shift)
        {
            vm.SelectionManager.Clear();

            foreach (var node in selected)
                vm.SelectionManager.Add(node);
        }
        else if (ctrl)
        {
            foreach (var node in selected)
                vm.SelectionManager.Toggle(node);
        }
        else if (shift)
        {
            foreach (var node in selected)
            {
                vm.SelectionManager.Remove(node);
            }
        }

        _layer?.Remove(_adorner);
        _adorner = null;

        _isSelecting = false;

        element.ReleaseMouseCapture();

        e.Handled = true;
    }

    private static bool IsOverNode(DependencyObject obj)
    {
        while (obj != null)
        {
            if (obj is FrameworkElement fe &&
                fe.DataContext is NodeViewModel)
                return true;

            obj = VisualTreeHelper.GetParent(obj);
        }

        return false;
    }

    private static DiagramViewModel? GetDiagram(object sender)
    {
        return (sender as FrameworkElement)?.DataContext as DiagramViewModel;
    }
}