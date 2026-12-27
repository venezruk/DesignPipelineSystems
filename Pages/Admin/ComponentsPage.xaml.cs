using DesignPipelineSystems.Models;
using DesignPipelineSystems.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace DesignPipelineSystems.Pages.Admin;

public sealed partial class ComponentsPage : Page
{
    private Component? _selected;

    public ComponentsPage()
    {
        InitializeComponent();
        Refresh();
    }

    private void Refresh()
    {
        List.ItemsSource = null;
        List.ItemsSource = AppServices.Components.GetAll();
    }

    private void List_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        _selected = List.SelectedItem as Component;
        if (_selected is null) return;
        NameBox.Text = _selected.Name;
        TypeBox.Text = _selected.Type;
        DiamBox.Text = _selected.Diameter.ToString();
        MatBox.Text = _selected.Material;
    }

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
        StatusText.Text = "Компонент добавлен";
    }

    private void Update_Click(object sender, RoutedEventArgs e)
    {
        if (_selected is null) return;
        _selected.Name = NameBox.Text.Trim();
        _selected.Type = TypeBox.Text;
        double.TryParse(DiamBox.Text, out var d);
        _selected.Diameter = d;
        _selected.Material = MatBox.Text;
        AppServices.Components.Update(_selected);
        Refresh();
        StatusText.Text = "Компонент изменён";
    }

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        if (_selected is null) return;
        AppServices.Components.Delete(_selected.Id);
        Refresh();
        StatusText.Text = "Компонент удалён";
    }
}