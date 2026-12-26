using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace DesignPipelineSystems.Pages.Designer;

public sealed partial class InputParametersPage : Page
{
    public InputParametersPage() => InitializeComponent();

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        StatusText.Text = $"Сохранено (заглушка): Cf={CfBox.Text}, Q={QBox.Text}, N={NBox.Text}";
    }
}