# Report PDF Excel

Shared reporting starter project built with ASP.NET Core Web API, QuestPDF, and ClosedXML.

## Features

- One shared report model rendered to both PDF and Excel
- ASP.NET Core Web API endpoints for downloading a sample sales report
- QuestPDF renderer for PDF output
- ClosedXML renderer for Excel output
- Native Excel value types preserved for numbers, dates, and booleans where possible
- Clean folder structure for adding new reports and renderers

## Project structure

```text
ReportPdfExcel.Api/
  Abstractions/
  Builders/
  Controllers/
  Data/
  Models/
  Renderers/
```

## Requirements

- .NET 8 SDK or later

## Run locally

```bash
cd report-pdf-excel

dotnet restore

dotnet run --project ReportPdfExcel.Api/ReportPdfExcel.Api.csproj
```

By default, the development profile listens on `http://localhost:5092` and Swagger is available at `http://localhost:5092/swagger`.

## API endpoints

- `GET /reports/sales/pdf`
- `GET /reports/sales/excel`

Example downloads:

```bash
curl -o sales-report.pdf http://localhost:5092/reports/sales/pdf
curl -o sales-report.xlsx http://localhost:5092/reports/sales/excel
```

## Architecture

1. `SalesReportDataSource` provides sample domain data.
2. `SalesReportBuilder` maps that data into the shared `ReportDocument` model.
3. `QuestPdfReportRenderer` and `ExcelReportRenderer` render the same report definition to different formats.
4. `ReportsController` exposes the downloads over HTTP.

To add a new report type, create a new builder implementing `IReportBuilder<TSource>` and a controller action that feeds the resulting `ReportDocument` into the registered `IReportRenderer` implementations.
