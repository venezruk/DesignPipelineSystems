using DesignPipelineSystems.Models;
using DesignPipelineSystems.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace DesignPipelineSystems.Pages.Admin;

public sealed partial class RulesPage : Page
{
    private DesignRule? _selected;

    public RulesPage()
    {
        InitializeComponent();
        Refresh();
    }

    private void Refresh()
    {
        List.ItemsSource = null;
        List.ItemsSource = AppServices.Rules.GetAll();
    }

    private void List_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        _selected = List.SelectedItem as DesignRule;
        if (_selected is null) return;
        NameBox.Text = _selected.Name;
        ExprBox.Text = _selected.Expression;
        DescBox.Text = _selected.Description;
    }

    private void Add_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NameBox.Text)) return;
        AppServices.Rules.Add(new DesignRule
        {
            Name = NameBox.Text.Trim(),
            Expression = ExprBox.Text,
            Description = DescBox.Text
        });
        Refresh();
        StatusText.Text = "Правило добавлено";
    }

    private void Update_Click(object sender, RoutedEventArgs e)
    {
        if (_selected is null) return;
        _selected.Name = NameBox.Text.Trim();
        _selected.Expression = ExprBox.Text;
        _selected.Description = DescBox.Text;
        AppServices.Rules.Update(_selected);
        Refresh();
        StatusText.Text = "Правило изменено";
    }

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        if (_selected is null) return;
        AppServices.Rules.Delete(_selected.Id);
        Refresh();
        StatusText.Text = "Правило удалено";
    }
}