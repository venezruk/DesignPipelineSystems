using DesignPipelineSystems.Services;
using Microsoft.UI.Xaml.Controls;

namespace DesignPipelineSystems.Pages.Designer;

public sealed partial class ViewDesignsPage : Page
{
    public ViewDesignsPage()
    {
        InitializeComponent();
        DesignsList.ItemsSource = AppServices.Designs.GetAll();
    }
}