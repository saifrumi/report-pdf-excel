namespace ReportPdfExcel.Api.Models;

public sealed class ReportColumn
{
    public required string Header { get; init; }

    public double Width { get; init; } = 1;
}
