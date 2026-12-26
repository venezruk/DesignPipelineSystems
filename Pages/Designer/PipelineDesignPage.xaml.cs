using DesignPipelineSystems.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace DesignPipelineSystems.Pages.Designer;

public sealed partial class PipelineDesignPage : Page
{
    public PipelineDesignPage()
    {
        InitializeComponent();
        ComponentsList.ItemsSource = AppServices.Components.GetAll();
    }

    private void Design_Click(object sender, RoutedEventArgs e)
    {
        // Заглушка: здесь будет вызов математического модуля
    }
}