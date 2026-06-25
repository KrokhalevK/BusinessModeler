using CommunityToolkit.Mvvm.ComponentModel;

namespace BusinessModeler.ViewModels;

public partial class MainViewModel : ObservableObject
{
    [ObservableProperty]
    private string title = "Business Modeler";

    public DiagramViewModel Diagram { get; }

    public MainViewModel()
    {
        Diagram = new DiagramViewModel();
    }
}