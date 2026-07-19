using ClosedXML.Excel;
using ReportPdfExcel.Api.Abstractions;
using ReportPdfExcel.Api.Models;

namespace ReportPdfExcel.Api.Renderers;

public sealed class ExcelReportRenderer : IReportRenderer
{
    public ReportFormat Format => ReportFormat.Excel;

    public string ContentType => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

    public string FileExtension => "xlsx";

    public byte[] Render(ReportDocument document)
    {
        using var workbook = new XLWorkbook();

        foreach (var section in document.Sections)
        {
            var worksheet = workbook.Worksheets.Add(GetWorksheetName(section, workbook.Worksheets.Count + 1));
            var currentRow = 1;

            worksheet.Cell(currentRow, 1).Value = document.Title;
            worksheet.Cell(currentRow, 1).Style.Font.Bold = true;
            worksheet.Cell(currentRow, 1).Style.Font.FontSize = 18;
            currentRow++;

            if (!string.IsNullOrWhiteSpace(document.Subtitle))
            {
                worksheet.Cell(currentRow, 1).Value = document.Subtitle;
                worksheet.Cell(currentRow, 1).Style.Font.FontColor = XLColor.DarkGray;
                currentRow += 2;
            }
            else
            {
                currentRow++;
            }

            foreach (var table in section.Tables)
            {
                currentRow = RenderTable(worksheet, table, currentRow);
            }

            worksheet.Columns().AdjustToContents();
        }

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    private static int RenderTable(IXLWorksheet worksheet, ReportTable table, int startRow)
    {
        var currentRow = startRow;

        if (!string.IsNullOrWhiteSpace(table.Title))
        {
            worksheet.Cell(currentRow, 1).Value = table.Title;
            worksheet.Cell(currentRow, 1).Style.Font.Bold = true;
            worksheet.Cell(currentRow, 1).Style.Font.FontSize = 14;
            currentRow++;
        }

        for (var columnIndex = 0; columnIndex < table.Columns.Count; columnIndex++)
        {
            var column = table.Columns[columnIndex];
            var cell = worksheet.Cell(currentRow, columnIndex + 1);
            cell.Value = column.Header;
            ApplyStyle(cell, new ReportStyle
            {
                Bold = true,
                BackgroundColorHex = "#D9E2F3",
                Alignment = HorizontalAlignment.Center
            });
            worksheet.Column(columnIndex + 1).Width = Math.Max(worksheet.Column(columnIndex + 1).Width, column.Width * 6);
        }

        if (table.FreezeHeader)
        {
            worksheet.SheetView.FreezeRows(currentRow);
        }

        currentRow++;

        foreach (var row in table.Rows)
        {
            for (var columnIndex = 0; columnIndex < row.Cells.Count; columnIndex++)
            {
                var reportCell = row.Cells[columnIndex];
                var cell = worksheet.Cell(currentRow, columnIndex + 1);
                SetCellValue(cell, reportCell.Value);
                ApplyStyle(cell, reportCell.Style, reportCell.Format);
            }

            currentRow++;
        }

        return currentRow + 1;
    }

    private static void SetCellValue(IXLCell cell, object? value)
    {
        switch (value)
        {
            case null:
                cell.Value = string.Empty;
                break;
            case string stringValue:
                cell.Value = stringValue;
                break;
            case int intValue:
                cell.Value = intValue;
                break;
            case long longValue:
                cell.Value = longValue;
                break;
            case decimal decimalValue:
                cell.Value = (double)decimalValue;
                break;
            case double doubleValue:
                cell.Value = doubleValue;
                break;
            case float floatValue:
                cell.Value = floatValue;
                break;
            case bool boolValue:
                cell.Value = boolValue;
                break;
            case DateOnly dateOnlyValue:
                cell.Value = dateOnlyValue.ToDateTime(TimeOnly.MinValue);
                break;
            case DateTime dateTimeValue:
                cell.Value = dateTimeValue;
                break;
            case TimeSpan timeSpanValue:
                cell.Value = timeSpanValue;
                break;
            default:
                cell.Value = value.ToString() ?? string.Empty;
                break;
        }
    }

    private static void ApplyStyle(IXLCell cell, ReportStyle style, string? format = null)
    {
        cell.Style.Font.Bold = style.Bold;
        cell.Style.Font.FontSize = style.FontSize;

        if (!string.IsNullOrWhiteSpace(style.BackgroundColorHex))
        {
            cell.Style.Fill.BackgroundColor = XLColor.FromHtml(style.BackgroundColorHex);
        }

        if (!string.IsNullOrWhiteSpace(style.FontColorHex))
        {
            cell.Style.Font.FontColor = XLColor.FromHtml(style.FontColorHex);
        }

        if (style.Border)
        {
            cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        }

        cell.Style.Alignment.Horizontal = style.Alignment switch
        {
            HorizontalAlignment.Center => XLAlignmentHorizontalValues.Center,
            HorizontalAlignment.Right => XLAlignmentHorizontalValues.Right,
            _ => XLAlignmentHorizontalValues.Left
        };

        if (!string.IsNullOrWhiteSpace(format))
        {
            cell.Style.NumberFormat.Format = format;
        }
    }

    private static string GetWorksheetName(ReportSection section, int index)
    {
        var rawName = string.IsNullOrWhiteSpace(section.WorksheetName) ? section.Title : section.WorksheetName;
        var invalidChars = Path.GetInvalidFileNameChars().Concat(['[', ']', '*', '?', '/', '\\']).Distinct().ToArray();
        var cleanedName = new string(rawName.Where(character => !invalidChars.Contains(character)).ToArray()).Trim();

        if (string.IsNullOrWhiteSpace(cleanedName))
        {
            cleanedName = $"Sheet{index}";
        }

        return cleanedName.Length > 31 ? cleanedName[..31] : cleanedName;
    }
}
