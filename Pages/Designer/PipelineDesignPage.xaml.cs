using DesignPipelineSystems.Models;
using DesignPipelineSystems.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.Storage.Pickers;
using WinRT.Interop;

namespace DesignPipelineSystems.Pages.Designer;

public sealed partial class PipelineDesignPage : Page
{
    private DatFileParser.ParsedDat? _parsedDat;
    private List<SpecificationItem> _specItems = new();

    public PipelineDesignPage()
    {
        InitializeComponent();
        SystemCombo.ItemsSource = AppServices.Systems.GetAll();
        SystemCombo.DisplayMemberPath = "Name";
    }

    private void CreateTask_Click(object sender, RoutedEventArgs e)
    {
        if (SystemCombo.SelectedItem is not PipelineSystem system)
        {
            StatusText.Text = "Выберите трубопроводную систему";
            return;
        }
        if (!double.TryParse(EfMinBox.Text, out var efMin) || !double.TryParse(EsMaxBox.Text, out var esMax))
        {
            StatusText.Text = "Введите числовые значения EFmin и ESmax";
            return;
        }

        StatusText.Text = $"ТЗ сформировано: {system.Name}, EF ≥ {efMin}, ES ≤ {esMax}";
    }

    private async void PickDat_Click(object sender, RoutedEventArgs e)
    {
        var picker = new FileOpenPicker();
        picker.FileTypeFilter.Add(".dat");
        picker.FileTypeFilter.Add(".txt");

        var hwnd = WindowNative.GetWindowHandle(App.MainWindowInstance);
        InitializeWithWindow.Initialize(picker, hwnd);

        var file = await picker.PickSingleFileAsync();
        if (file is null) return;

        _parsedDat = AppServices.DatParser.Parse(file.Path);
        DatInfoText.Text = $"Файл загружен: {file.Name} | Аппаратов: {_parsedDat.ApparatusCount}, Баз: {_parsedDat.BaseCount}, Форм: {_parsedDat.FormCount}";
    }

    private void BuildSpec_Click(object sender, RoutedEventArgs e)
    {
        if (_parsedDat is null)
        {
            DatInfoText.Text = "Сначала загрузите файл .dat";
            return;
        }

        var components = AppServices.Components.GetAll();
        _specItems = AppServices.SpecBuilder.Build(_parsedDat, components);
        SpecList.ItemsSource = null;
        SpecList.ItemsSource = _specItems;
        DatInfoText.Text = $"Спецификация сформирована: {_specItems.Count} позиций";
    }

    private async void ExportExcel_Click(object sender, RoutedEventArgs e)
    {
        if (_specItems.Count == 0)
        {
            DatInfoText.Text = "Нет спецификации для экспорта";
            return;
        }

        var picker = new FileSavePicker();
        picker.FileTypeChoices.Add("Excel", new List<string> { ".xlsx" });
        picker.SuggestedFileName = "Specification";

        var hwnd = WindowNative.GetWindowHandle(App.MainWindowInstance);
        InitializeWithWindow.Initialize(picker, hwnd);

        var file = await picker.PickSaveFileAsync();
        if (file is null) return;

        AppServices.Excel.ExportSpecification(file.Path, _specItems);
        DatInfoText.Text = $"Экспортировано в {file.Path}";
    }
}