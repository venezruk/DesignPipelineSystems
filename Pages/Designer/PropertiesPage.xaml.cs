using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace DesignPipelineSystems.Pages.Designer;

public sealed partial class PropertiesPage : Page
{
    public PropertiesPage() => InitializeComponent();

    private void Calc_Click(object sender, RoutedEventArgs e)
    {
        EfText.Text = "EF: 120 мл/ч";
        EsText.Text = "ES: 45 Вт * ч";
        StatusText.Text = "Расчёт выполнен";
    }
}