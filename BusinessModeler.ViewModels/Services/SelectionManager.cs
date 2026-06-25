using System.Collections.ObjectModel;

namespace BusinessModeler.ViewModels.Services;

public class SelectionManager
{
    public ObservableCollection<NodeViewModel> SelectedNodes { get; } = new();

    public void SelectOnly(NodeViewModel node)
    {
        Clear();
        Add(node);
    }

    public void Add(NodeViewModel node)
    {
        if (!SelectedNodes.Contains(node))
        {
            SelectedNodes.Add(node);
            node.IsSelected = true;
        }
    }

    public void Remove(NodeViewModel node)
    {
        if (SelectedNodes.Contains(node))
        {
            SelectedNodes.Remove(node);
            node.IsSelected = false;
        }
    }

    public void Toggle(NodeViewModel node)
    {
        if (node.IsSelected)
            Remove(node);
        else
            Add(node);
    }

    public void Clear()
    {
        foreach (var node in SelectedNodes.ToList())
            node.IsSelected = false;

        SelectedNodes.Clear();
    }
}