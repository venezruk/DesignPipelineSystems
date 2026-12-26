using DesignPipelineSystems.Models;
using DesignPipelineSystems.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace DesignPipelineSystems.Pages.Admin;

public sealed partial class CimModelsPage : Page
{
    public CimModelsPage()
    {
        InitializeComponent();
        Refresh();
    }

    private void Refresh() => CimList.ItemsSource = AppServices.Cims.GetAll();

    private void Add_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NameBox.Text)) return;
        AppServices.Cims.Add(new CimModel { Name = NameBox.Text.Trim(), Description = DescBox.Text });
        Refresh();
    }
}