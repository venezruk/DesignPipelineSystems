using DesignPipelineSystems.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace DesignPipelineSystems.Pages.Designer;

public sealed partial class CheckPipelinePage : Page
{
    public CheckPipelinePage()
    {
        InitializeComponent();
        SystemsList.ItemsSource = AppServices.Systems.GetAll();
    }

    private void Check_Click(object sender, RoutedEventArgs e)
    {
        // Заглушка: здесь будет проверка по правилам и ограничениям
    }
}