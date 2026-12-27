using DesignPipelineSystems.Models;
using DesignPipelineSystems.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace DesignPipelineSystems.Pages.Admin;

public sealed partial class DesignResultsPage : Page
{
    private DesignResult? _selected;

    public DesignResultsPage()
    {
        InitializeComponent();
        Refresh();
    }

    private void Refresh()
    {
        List.ItemsSource = null;
        List.ItemsSource = AppServices.Designs.GetAll();
    }

    private void List_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        _selected = List.SelectedItem as DesignResult;
        if (_selected is null) return;
        NameBox.Text = _selected.Name;
        EfBox.Text = _selected.EF.ToString();
        EsBox.Text = _selected.ES.ToString();
        SpecBox.Text = _selected.Specification;
        ValidBox.IsChecked = _selected.IsValid;
    }

    private void Add_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NameBox.Text)) return;
        double.TryParse(EfBox.Text, out var ef);
        double.TryParse(EsBox.Text, out var es);
        AppServices.Designs.Add(new DesignResult
        {
            Name = NameBox.Text.Trim(),
            EF = ef,
            ES = es,
            IsValid = ValidBox.IsChecked == true,
            Specification = SpecBox.Text,
            CreatedAt = DateTime.Now
        });
        Refresh();
        StatusText.Text = "ЦИМ-2 добавлена";
    }

    private void Update_Click(object sender, RoutedEventArgs e)
    {
        if (_selected is null) return;
        _selected.Name = NameBox.Text.Trim();
        double.TryParse(EfBox.Text, out var ef);
        double.TryParse(EsBox.Text, out var es);
        _selected.EF = ef;
        _selected.ES = es;
        _selected.IsValid = ValidBox.IsChecked == true;
        _selected.Specification = SpecBox.Text;
        AppServices.Designs.Update(_selected);
        Refresh();
        StatusText.Text = "ЦИМ-2 изменена";
    }

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        if (_selected is null) return;
        AppServices.Designs.Delete(_selected.Id);
        Refresh();
        StatusText.Text = "ЦИМ-2 удалена";
    }
}