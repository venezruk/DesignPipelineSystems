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
    private double _efMin;
    private double _esMax;

    public PipelineDesignPage()
    {
        InitializeComponent();
    }

    private void CreateTask_Click(object sender, RoutedEventArgs e)
    {
        if (!double.TryParse(EfMinBox.Text, out _efMin) || !double.TryParse(EsMaxBox.Text, out _esMax))
        {
            StatusText.Text = "Введите числовые значения EFmin и ESmax";
            return;
        }

        StatusText.Text = $"ТЗ сформировано: EF ≥ {_efMin} мл/ч, ES ≤ {_esMax} Вт·ч";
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

    private void RunVerification_Click(object sender, RoutedEventArgs e)
    {
        if (!TryBuildInput(out var input)) return;

        var result = AppServices.Verification.Calculate(input, logSteps: false);

        VerificationResultText.Text =
            $"Производительность: {result.RequiredEfficiency:F2} мл/ч (требуется ≥ {result.MinEfficiency})\n" +
            $"Энергопотребление: {result.RequiredPower:F2} Вт·ч (требуется ≤ {result.MaxPower})\n" +
            $"Результат: {(result.IsValid ? "соответствует ТЗ" : "не соответствует ТЗ")}";
    }

    private void WatchSteps_Click(object sender, RoutedEventArgs e)
    {
        if (!TryBuildInput(out var input)) return;

        var result = AppServices.Verification.Calculate(input, logSteps: true);

        var dialog = new ContentDialog
        {
            Title = "Шаги поверочного расчёта",
            Content = new ScrollViewer
            {
                Content = new TextBlock
                {
                    Text = result.Log,
                    TextWrapping = TextWrapping.Wrap,
                    FontFamily = new Microsoft.UI.Xaml.Media.FontFamily("Consolas"),
                    FontSize = 12
                }
            },
            CloseButtonText = "Закрыть",
            XamlRoot = XamlRoot
        };
        _ = dialog.ShowAsync();
    }

    private bool TryBuildInput(out VerificationCalculatorService.CalculationInput input)
    {
        input = new();

        if (_parsedDat is null)
        {
            VerificationResultText.Text = "Сначала загрузите файл .dat";
            return false;
        }
        if (_specItems.Count == 0)
        {
            VerificationResultText.Text = "Сначала сформируйте спецификацию";
            return false;
        }
        if (_efMin <= 0 || _esMax <= 0)
        {
            VerificationResultText.Text = "Сначала сформируйте ТЗ (EFmin и ESmax)";
            return false;
        }
        if (!double.TryParse(OperationTimeBox.Text, out var operationTime) || operationTime <= 0)
        {
            VerificationResultText.Text = "Некорректное время работы";
            return false;
        }

        var components = AppServices.Components.GetAll();
        var parsedSpec = AppServices.SpecParser.Parse(_specItems, components);

        input = new VerificationCalculatorService.CalculationInput
        {
            MinEff = _efMin,
            MaxPower = _esMax,
            OperationTimeH = operationTime,
            TotalSteps = _parsedDat.ApparatusCount > 0 ? _parsedDat.ApparatusCount : 1,
            ProductFlowMlh = 60,
            OrganicFlowMlh = 420,
            SpecItems = parsedSpec
        };
        return true;
    }
}