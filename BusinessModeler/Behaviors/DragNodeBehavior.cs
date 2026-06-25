using BusinessModeler.Core.Enums;
using BusinessModeler.ViewModels;
using System.Windows;
using System.Windows.Input;

namespace BusinessModeler.Behaviors;

public static class DragNodeBehavior
{
    public static readonly DependencyProperty IsEnabledProperty = DependencyProperty.RegisterAttached(
            "IsEnabled",
            typeof(bool),
            typeof(DragNodeBehavior),
            new PropertyMetadata(false, OnChanged));

    public static bool GetIsEnabled(DependencyObject obj)
        => (bool)obj.GetValue(IsEnabledProperty);

    public static void SetIsEnabled(DependencyObject obj, bool value)
        => obj.SetValue(IsEnabledProperty, value);

    private static void OnChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (d is FrameworkElement element)
        {
            element.MouseLeftButtonDown += Element_MouseLeftButtonDown;
            element.MouseMove += Element_MouseMove;
            element.MouseLeftButtonUp += Element_MouseLeftButtonUp;
        }
    }


    private static bool _dragging;
    private static bool _wasDragged;

    private static Point _mouseStart;

    private const double DragThreshold = 4;

    private static readonly Dictionary<NodeViewModel, Point> _dragNodes = new();

    private static void Element_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (sender is not FrameworkElement element)
            return;

        if (element.DataContext is not NodeViewModel vm)
            return;

        if (vm.Diagram?.CurrentTool == EditorTool.Connector)
        {
            if (vm.Diagram.HasConnectorStart())
                vm.Diagram.FinishConnector(vm);
            else
                vm.Diagram.BeginConnector(vm);

            e.Handled = true;
            return;
        }

        _dragging = true;
        _wasDragged = false;

        _mouseStart = e.GetPosition(null);

        _dragNodes.Clear();

        bool ctrl =
            Keyboard.Modifiers.HasFlag(
                ModifierKeys.Control);

        if (ctrl)
        {
            foreach (var node in vm.Diagram!.SelectionManager.SelectedNodes)
            {
                _dragNodes[node] = new Point(node.X, node.Y);
            }
        }
        else
        {
            _dragNodes[vm] = new Point(vm.X, vm.Y);
        }

        // Если кликнули по невыделенному объекту,
        // готовим перемещение только его самого
        if (_dragNodes.Count == 0)
        {
            _dragNodes[vm] = new Point(vm.X, vm.Y);
        }

        element.CaptureMouse();

        e.Handled = true;
    }


    private static void Element_MouseMove(object sender, MouseEventArgs e)
    {
        if (!_dragging)
            return;

        if (sender is not FrameworkElement element)
            return;

        if (element.DataContext is not NodeViewModel)
            return;

        var current = e.GetPosition(null);

        var dx = current.X - _mouseStart.X;
        var dy = current.Y - _mouseStart.Y;

        if (Math.Abs(dx) > DragThreshold ||
            Math.Abs(dy) > DragThreshold)
        {
            _wasDragged = true;
        }

        var ctrl =
            Keyboard.Modifiers.HasFlag(ModifierKeys.Control);

        var shift =
            Keyboard.Modifiers.HasFlag(ModifierKeys.Shift);

        if (shift)
        {
            if (Math.Abs(dx) > Math.Abs(dy))
                dy = 0;
            else
                dx = 0;
        }

        foreach (var pair in _dragNodes)
        {
            var node = pair.Key;
            var start = pair.Value;

            var x = start.X + dx;
            var y = start.Y + dy;

            var snap = !ctrl;

            if (snap)
            {
                x = Snap(x);
                y = Snap(y);
            }

            node.X = x;
            node.Y = y;
        }
    }

    private static void Element_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        if (sender is not FrameworkElement element)
            return;

        if (element.DataContext is not NodeViewModel vm)
            return;

        if (!_wasDragged)
        {
            var selection = vm.Diagram?.SelectionManager;

            if (selection != null)
            {
                bool ctrl =
                    Keyboard.Modifiers.HasFlag(
                        ModifierKeys.Control);

                if (ctrl)
                {
                    selection.Toggle(vm);
                }
                else
                {
                    selection.SelectOnly(vm);
                }
            }
        }

        _dragging = false;

        element.ReleaseMouseCapture();

        e.Handled = true;
    }

    private static double Snap(double value)
    {
        const int gridSize = 10;

        return Math.Round(value / gridSize) * gridSize;
    }
}