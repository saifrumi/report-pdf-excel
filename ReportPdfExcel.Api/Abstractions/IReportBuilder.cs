namespace ReportPdfExcel.Api.Abstractions;

using ReportPdfExcel.Api.Models;

public interface IReportBuilder<in TSource>
{
    ReportDocument Build(TSource source);
}
