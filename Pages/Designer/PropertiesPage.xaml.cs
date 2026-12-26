using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace DesignPipelineSystems.Pages.Designer;

public sealed partial class PropertiesPage : Page
{
    public PropertiesPage() => InitializeComponent();

    private void Calc_Click(object sender, RoutedEventArgs e)
    {
        EfText.Text = "EF: 120 (заглушка)";
        EsText.Text = "ES: 45 (заглушка)";
        StatusText.Text = "Расчёт выполнен (заглушка)";
    }
}