using DesignPipelineSystems.Models;
using DesignPipelineSystems.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace DesignPipelineSystems.Pages.Admin;

public sealed partial class ConstraintsPage : Page
{
    public ConstraintsPage()
    {
        InitializeComponent();
        Refresh();
    }

    private void Refresh() => List.ItemsSource = AppServices.Constraints.GetAll();

    private void Add_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NameBox.Text)) return;
        double.TryParse(MinBox.Text, out var min);
        double.TryParse(MaxBox.Text, out var max);
        AppServices.Constraints.Add(new TechConstraint
        {
            Name = NameBox.Text.Trim(),
            MinValue = min,
            MaxValue = max,
            Unit = UnitBox.Text
        });
        Refresh();
    }
}