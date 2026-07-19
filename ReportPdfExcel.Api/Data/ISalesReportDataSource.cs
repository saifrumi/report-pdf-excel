namespace ReportPdfExcel.Api.Data;

public interface ISalesReportDataSource
{
    IReadOnlyList<SaleRecord> GetSales();
}
