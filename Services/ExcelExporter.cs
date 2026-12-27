using ClosedXML.Excel;
using DesignPipelineSystems.Models;

namespace DesignPipelineSystems.Services;

public sealed class ExcelExporter
{
    public void ExportSpecification(string filePath, IEnumerable<SpecificationItem> items)
    {
        using var workbook = new XLWorkbook();
        var ws = workbook.Worksheets.Add("Спецификация");

        ws.Cell(1, 1).Value = "Название элемента";
        ws.Cell(1, 2).Value = "Количество";
        ws.Cell(1, 3).Value = "Характеристики";

        var headerRange = ws.Range(1, 1, 1, 3);
        headerRange.Style.Font.Bold = true;
        headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;

        int row = 2;
        foreach (var item in items)
        {
            ws.Cell(row, 1).Value = item.Name;
            ws.Cell(row, 2).Value = item.Quantity;
            ws.Cell(row, 3).Value = item.Characteristics;
            row++;
        }

        ws.Columns().AdjustToContents();
        workbook.SaveAs(filePath);
    }
}