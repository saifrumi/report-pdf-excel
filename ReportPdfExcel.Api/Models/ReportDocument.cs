namespace ReportPdfExcel.Api.Models;

public sealed class ReportDocument
{
    public required string Title { get; init; }

    public string? Subtitle { get; init; }

    public DateTime GeneratedOnUtc { get; init; } = DateTime.UtcNow;

    public List<ReportSection> Sections { get; init; } = [];
}
