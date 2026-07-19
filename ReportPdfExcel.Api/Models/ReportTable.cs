namespace ReportPdfExcel.Api.Models;

public sealed class ReportTable
{
    public string? Title { get; init; }

    public bool FreezeHeader { get; init; } = true;

    public List<ReportColumn> Columns { get; init; } = [];

    public List<ReportRow> Rows { get; init; } = [];
}
