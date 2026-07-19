namespace ReportPdfExcel.Api.Abstractions;

using ReportPdfExcel.Api.Models;

public interface IReportRenderer
{
    ReportFormat Format { get; }

    string ContentType { get; }

    string FileExtension { get; }

    byte[] Render(ReportDocument document);
}
