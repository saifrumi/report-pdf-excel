namespace ReportPdfExcel.Api.Data;

public sealed class SaleRecord
{
    public required DateOnly OrderDate { get; init; }

    public required string Region { get; init; }

    public required string SalesPerson { get; init; }

    public required string Product { get; init; }

    public required int Quantity { get; init; }

    public required decimal UnitPrice { get; init; }

    public decimal Total => Quantity * UnitPrice;
}
