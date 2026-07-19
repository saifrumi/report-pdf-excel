using System.Globalization;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using ReportPdfExcel.Api.Abstractions;
using ReportPdfExcel.Api.Models;

namespace ReportPdfExcel.Api.Renderers;

public sealed class QuestPdfReportRenderer : IReportRenderer
{
    public ReportFormat Format => ReportFormat.Pdf;

    public string ContentType => "application/pdf";

    public string FileExtension => "pdf";

    public byte[] Render(ReportDocument document)
    {
        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Margin(24);
                page.Size(PageSizes.A4.Landscape());
                page.DefaultTextStyle(TextStyle.Default.FontSize(10));

                page.Header().Column(column =>
                {
                    column.Item().Text(document.Title).FontSize(20).Bold();

                    if (!string.IsNullOrWhiteSpace(document.Subtitle))
                    {
                        column.Item().PaddingTop(2).Text(document.Subtitle).FontSize(10).FontColor(Colors.Grey.Darken1);
                    }
                });

                page.Content().Column(column =>
                {
                    foreach (var section in document.Sections)
                    {
                        column.Item().PaddingTop(16).Text(section.Title).FontSize(14).Bold();

                        foreach (var table in section.Tables)
                        {
                            RenderTable(column, table);

                            if (table.PageBreakAfter)
                            {
                                column.Item().PageBreak();
                            }
                        }
                    }
                });

                page.Footer().AlignRight().Text(text =>
                {
                    text.Span("Generated ");
                    text.Span(document.GeneratedOnUtc.ToString("yyyy-MM-dd HH:mm 'UTC'", CultureInfo.InvariantCulture));
                    text.Span(" • Page ");
                    text.CurrentPageNumber();
                    text.Span(" of ");
                    text.TotalPages();
                });
            });
        }).GeneratePdf();
    }

    private static void RenderTable(ColumnDescriptor column, ReportTable table)
    {
        if (!string.IsNullOrWhiteSpace(table.Title))
        {
            column.Item().PaddingTop(10).Text(table.Title).FontSize(12).SemiBold();
        }

        column.Item().PaddingTop(6).Table(tableDescriptor =>
        {
            tableDescriptor.ColumnsDefinition(columns =>
            {
                foreach (var reportColumn in table.Columns)
                {
                    columns.RelativeColumn((float)reportColumn.Width);
                }
            });

            tableDescriptor.Header(header =>
            {
                foreach (var reportColumn in table.Columns)
                {
                    header.Cell().Element(container => ApplyCellStyle(container, new ReportStyle
                    {
                        Bold = true,
                        BackgroundColorHex = "#D9E2F3",
                        Alignment = Models.HorizontalAlignment.Center
                    })).Text(reportColumn.Header).Bold();
                }
            });

            foreach (var row in table.Rows)
            {
                foreach (var cell in row.Cells)
                {
                    var colSpan = Math.Max(1, cell.ColSpan);
                    var rowSpan = Math.Max(1, cell.RowSpan);

                    tableDescriptor.Cell()
                        .ColumnSpan((uint)colSpan)
                        .RowSpan((uint)rowSpan)
                        .Element(container => ApplyCellStyle(container, cell.Style))
                        .Element(container => ApplyAlignment(container, cell.Style.Alignment))
                        .Text(text =>
                        {
                            var span = text.Span(FormatValue(cell.Value, cell.Format));
                            span.FontSize(cell.Style.FontSize);

                            if (cell.Style.Bold)
                            {
                                span.Bold();
                            }

                            if (!string.IsNullOrWhiteSpace(cell.Style.FontColorHex))
                            {
                                span.FontColor(cell.Style.FontColorHex);
                            }
                        });
                }
            }
        });
    }

    private static IContainer ApplyCellStyle(IContainer container, ReportStyle style)
    {
        container = container.Padding(4);

        if (style.Border)
        {
            container = container.Border(1).BorderColor(Colors.Grey.Lighten2);
        }

        if (!string.IsNullOrWhiteSpace(style.BackgroundColorHex))
        {
            container = container.Background(style.BackgroundColorHex);
        }

        return container;
    }

    private static IContainer ApplyAlignment(IContainer container, Models.HorizontalAlignment alignment) => alignment switch
    {
        Models.HorizontalAlignment.Center => container.AlignCenter(),
        Models.HorizontalAlignment.Right => container.AlignRight(),
        _ => container.AlignLeft()
    };

    private static string FormatValue(object? value, string? format)
    {
        return value switch
        {
            null => string.Empty,
            DateTime dateTimeValue when !string.IsNullOrWhiteSpace(format) => dateTimeValue.ToString(format, CultureInfo.InvariantCulture),
            DateOnly dateOnlyValue when !string.IsNullOrWhiteSpace(format) => dateOnlyValue.ToString(format, CultureInfo.InvariantCulture),
            IFormattable formattable when !string.IsNullOrWhiteSpace(format) => formattable.ToString(format, CultureInfo.InvariantCulture),
            DateTime dateTimeValue => dateTimeValue.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            DateOnly dateOnlyValue => dateOnlyValue.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            _ => value.ToString() ?? string.Empty
        };
    }
}
