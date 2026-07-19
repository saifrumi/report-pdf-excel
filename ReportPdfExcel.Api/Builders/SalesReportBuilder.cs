using ReportPdfExcel.Api.Abstractions;
using ReportPdfExcel.Api.Data;
using ReportPdfExcel.Api.Models;

namespace ReportPdfExcel.Api.Builders;

public sealed class SalesReportBuilder : IReportBuilder<IReadOnlyList<SaleRecord>>
{
    private static readonly ReportStyle HeaderStyle = new()
    {
        Bold = true,
        FontSize = 10,
        BackgroundColorHex = "#D9E2F3",
        Alignment = HorizontalAlignment.Center
    };

    private static readonly ReportStyle TextStyle = new();

    private static readonly ReportStyle NumericStyle = new()
    {
        Alignment = HorizontalAlignment.Right
    };

    private static readonly ReportStyle TotalLabelStyle = new()
    {
        Bold = true,
        BackgroundColorHex = "#E2F0D9"
    };

    private static readonly ReportStyle TotalValueStyle = new()
    {
        Bold = true,
        BackgroundColorHex = "#E2F0D9",
        Alignment = HorizontalAlignment.Right
    };

    public ReportDocument Build(IReadOnlyList<SaleRecord> sales)
    {
        var orderedSales = sales
            .OrderBy(record => record.OrderDate)
            .ThenBy(record => record.Region)
            .ThenBy(record => record.Product)
            .ToList();

        var totalRevenue = orderedSales.Sum(record => record.Total);
        var totalUnits = orderedSales.Sum(record => record.Quantity);
        var dateRange = orderedSales.Count == 0
            ? "No sample sales data"
            : $"{orderedSales.Min(record => record.OrderDate):yyyy-MM-dd} to {orderedSales.Max(record => record.OrderDate):yyyy-MM-dd}";

        var table = new ReportTable
        {
            Title = "Sales Transactions",
            Columns =
            [
                new() { Header = "Order Date", Width = 1.5 },
                new() { Header = "Region", Width = 2.2 },
                new() { Header = "Sales Person", Width = 2.1 },
                new() { Header = "Product", Width = 2.8 },
                new() { Header = "Quantity", Width = 1.2 },
                new() { Header = "Unit Price", Width = 1.4 },
                new() { Header = "Total", Width = 1.5 }
            ],
            Rows = orderedSales.Select(record => new ReportRow
            {
                Cells =
                [
                    new() { Value = record.OrderDate.ToDateTime(TimeOnly.MinValue), Format = "yyyy-MM-dd", Style = TextStyle },
                    new() { Value = record.Region, Style = TextStyle },
                    new() { Value = record.SalesPerson, Style = TextStyle },
                    new() { Value = record.Product, Style = TextStyle },
                    new() { Value = record.Quantity, Format = "0", Style = NumericStyle },
                    new() { Value = record.UnitPrice, Format = "#,##0.00", Style = NumericStyle },
                    new() { Value = record.Total, Format = "#,##0.00", Style = NumericStyle }
                ]
            }).ToList()
        };

        table.Rows.Add(new ReportRow
        {
            Cells =
            [
                new() { Value = "Grand Total", Style = TotalLabelStyle },
                new() { Value = string.Empty, Style = TotalLabelStyle },
                new() { Value = string.Empty, Style = TotalLabelStyle },
                new() { Value = $"{orderedSales.Count} orders", Style = TotalLabelStyle },
                new() { Value = totalUnits, Format = "0", Style = TotalValueStyle },
                new() { Value = string.Empty, Style = TotalLabelStyle },
                new() { Value = totalRevenue, Format = "#,##0.00", Style = TotalValueStyle }
            ]
        });

        return new ReportDocument
        {
            Title = "Sales Report",
            Subtitle = $"Sample sales data covering {dateRange}",
            Sections =
            [
                new()
                {
                    Title = "Sales Overview",
                    WorksheetName = "Sales Overview",
                    Tables = [table]
                },
                new()
                {
                    Title = "Report Summary",
                    WorksheetName = "Summary",
                    Tables =
                    [
                        new ReportTable
                        {
                            Title = "Key Metrics",
                            Columns =
                            [
                                new() { Header = "Metric", Width = 2.5 },
                                new() { Header = "Value", Width = 1.5 }
                            ],
                            Rows =
                            [
                                new ReportRow
                                {
                                    Cells =
                                    [
                                        new() { Value = "Orders", Style = HeaderStyle },
                                        new() { Value = orderedSales.Count, Format = "0", Style = NumericStyle }
                                    ]
                                },
                                new ReportRow
                                {
                                    Cells =
                                    [
                                        new() { Value = "Units Sold", Style = HeaderStyle },
                                        new() { Value = totalUnits, Format = "0", Style = NumericStyle }
                                    ]
                                },
                                new ReportRow
                                {
                                    Cells =
                                    [
                                        new() { Value = "Revenue", Style = HeaderStyle },
                                        new() { Value = totalRevenue, Format = "#,##0.00", Style = NumericStyle }
                                    ]
                                }
                            ]
                        }
                    ]
                }
            ]
        };
    }
}
