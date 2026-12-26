using DesignPipelineSystems.Models;
using DesignPipelineSystems.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace DesignPipelineSystems.Pages.Admin;

public sealed partial class RulesPage : Page
{
    public RulesPage()
    {
        InitializeComponent();
        Refresh();
    }

    private void Refresh() => List.ItemsSource = AppServices.Rules.GetAll();

    private void Add_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NameBox.Text)) return;
        AppServices.Rules.Add(new DesignRule { Name = NameBox.Text.Trim(), Expression = ExprBox.Text });
        Refresh();
    }
}