namespace ReportPdfExcel.Api.Models;

public sealed class ReportSection
{
    public required string Title { get; init; }

    public string? WorksheetName { get; init; }

    public List<ReportTable> Tables { get; init; } = [];
}
