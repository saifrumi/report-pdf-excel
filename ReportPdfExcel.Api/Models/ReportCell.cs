namespace ReportPdfExcel.Api.Models;

public sealed class ReportCell
{
    public object? Value { get; init; }

    public string? Format { get; init; }

    public ReportStyle Style { get; init; } = new();
}
