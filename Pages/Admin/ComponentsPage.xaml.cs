using DesignPipelineSystems.Models;
using DesignPipelineSystems.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace DesignPipelineSystems.Pages.Admin;

public sealed partial class ComponentsPage : Page
{
    public ComponentsPage()
    {
        InitializeComponent();
        Refresh();
    }

    private void Refresh() => List.ItemsSource = AppServices.Components.GetAll();

    private void Add_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NameBox.Text)) return;
        double.TryParse(DiamBox.Text, out var d);
        AppServices.Components.Add(new Component
        {
            Name = NameBox.Text.Trim(),
            Type = TypeBox.Text,
            Diameter = d,
            Material = MatBox.Text
        });
        Refresh();
    }
}