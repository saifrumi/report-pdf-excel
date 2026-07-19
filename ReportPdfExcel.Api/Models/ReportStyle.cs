namespace ReportPdfExcel.Api.Models;

public sealed class ReportStyle
{
    public bool Bold { get; init; }

    public float FontSize { get; init; } = 10;

    public string? BackgroundColorHex { get; init; }

    public string? FontColorHex { get; init; }

    public HorizontalAlignment Alignment { get; init; } = HorizontalAlignment.Left;

    public bool Border { get; init; } = true;
}
