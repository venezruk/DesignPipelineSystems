using DesignPipelineSystems.Models;
using DesignPipelineSystems.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace DesignPipelineSystems.Pages.Admin;

public sealed partial class ConstraintsPage : Page
{
    private TechConstraint? _selected;

    public ConstraintsPage()
    {
        InitializeComponent();
        Refresh();
    }

    private void Refresh()
    {
        List.ItemsSource = null;
        List.ItemsSource = AppServices.Constraints.GetAll();
    }

    private void List_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        _selected = List.SelectedItem as TechConstraint;
        if (_selected is null) return;
        NameBox.Text = _selected.Name;
        MinBox.Text = _selected.MinValue.ToString();
        MaxBox.Text = _selected.MaxValue.ToString();
        UnitBox.Text = _selected.Unit;
    }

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
        StatusText.Text = "Ограничение добавлено";
    }

    private void Update_Click(object sender, RoutedEventArgs e)
    {
        if (_selected is null) return;
        _selected.Name = NameBox.Text.Trim();
        double.TryParse(MinBox.Text, out var min);
        double.TryParse(MaxBox.Text, out var max);
        _selected.MinValue = min;
        _selected.MaxValue = max;
        _selected.Unit = UnitBox.Text;
        AppServices.Constraints.Update(_selected);
        Refresh();
        StatusText.Text = "Ограничение изменено";
    }

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        if (_selected is null) return;
        AppServices.Constraints.Delete(_selected.Id);
        Refresh();
        StatusText.Text = "Ограничение удалено";
    }
}