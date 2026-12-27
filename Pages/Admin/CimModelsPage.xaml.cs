using DesignPipelineSystems.Models;
using DesignPipelineSystems.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace DesignPipelineSystems.Pages.Admin;

public sealed partial class CimModelsPage : Page
{
    private CimModel? _selected;

    public CimModelsPage()
    {
        InitializeComponent();
        Refresh();
    }

    private void Refresh()
    {
        CimList.ItemsSource = null;
        CimList.ItemsSource = AppServices.Cims.GetAll();
    }

    private void List_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        _selected = CimList.SelectedItem as CimModel;
        if (_selected is null) return;
        NameBox.Text = _selected.Name;
        DescBox.Text = _selected.Description;
        VersionBox.Text = _selected.Version;
    }

    private void Add_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NameBox.Text)) return;
        AppServices.Cims.Add(new CimModel
        {
            Name = NameBox.Text.Trim(),
            Description = DescBox.Text,
            Version = string.IsNullOrWhiteSpace(VersionBox.Text) ? "0.1" : VersionBox.Text.Trim()
        });
        Refresh();
        StatusText.Text = "ЦИМ-1 добавлена";
    }

    private void Update_Click(object sender, RoutedEventArgs e)
    {
        if (_selected is null) return;
        _selected.Name = NameBox.Text.Trim();
        _selected.Description = DescBox.Text;
        _selected.Version = VersionBox.Text;
        AppServices.Cims.Update(_selected);
        Refresh();
        StatusText.Text = "ЦИМ-1 изменена";
    }

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        if (_selected is null) return;
        AppServices.Cims.Delete(_selected.Id);
        Refresh();
        StatusText.Text = "ЦИМ-1 удалена";
    }
}