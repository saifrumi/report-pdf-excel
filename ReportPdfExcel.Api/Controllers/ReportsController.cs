using Microsoft.AspNetCore.Mvc;
using ReportPdfExcel.Api.Abstractions;
using ReportPdfExcel.Api.Builders;
using ReportPdfExcel.Api.Data;
using ReportPdfExcel.Api.Models;

namespace ReportPdfExcel.Api.Controllers;

[ApiController]
[Route("reports")]
public sealed class ReportsController : ControllerBase
{
    private readonly IReportBuilder<IReadOnlyList<SaleRecord>> _salesReportBuilder;
    private readonly IEnumerable<IReportRenderer> _reportRenderers;
    private readonly ISalesReportDataSource _salesReportDataSource;

    public ReportsController(
        IReportBuilder<IReadOnlyList<SaleRecord>> salesReportBuilder,
        IEnumerable<IReportRenderer> reportRenderers,
        ISalesReportDataSource salesReportDataSource)
    {
        _salesReportBuilder = salesReportBuilder;
        _reportRenderers = reportRenderers;
        _salesReportDataSource = salesReportDataSource;
    }

    [HttpGet("sales/pdf")]
    public IActionResult GetSalesPdf()
    {
        return BuildSalesReportResponse(ReportFormat.Pdf);
    }

    [HttpGet("sales/excel")]
    public IActionResult GetSalesExcel()
    {
        return BuildSalesReportResponse(ReportFormat.Excel);
    }

    private IActionResult BuildSalesReportResponse(ReportFormat format)
    {
        var sales = _salesReportDataSource.GetSales();
        var report = _salesReportBuilder.Build(sales);

        var renderer = _reportRenderers.FirstOrDefault(reportRenderer => reportRenderer.Format == format);
        if (renderer is null)
        {
            return Problem(
                detail: $"No renderer is registered for the {format} format.",
                statusCode: StatusCodes.Status500InternalServerError);
        }

        var fileName = $"sales-report.{renderer.FileExtension}";
        var fileBytes = renderer.Render(report);

        return File(fileBytes, renderer.ContentType, fileName);
    }
}
