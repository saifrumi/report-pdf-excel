using QuestPDF.Infrastructure;
using ReportPdfExcel.Api.Abstractions;
using ReportPdfExcel.Api.Builders;
using ReportPdfExcel.Api.Data;
using ReportPdfExcel.Api.Renderers;

var builder = WebApplication.CreateBuilder(args);

QuestPDF.Settings.License = LicenseType.Community;

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<ISalesReportDataSource, SalesReportDataSource>();
builder.Services.AddSingleton<IReportBuilder<IReadOnlyList<SaleRecord>>, SalesReportBuilder>();
builder.Services.AddSingleton<IReportRenderer, QuestPdfReportRenderer>();
builder.Services.AddSingleton<IReportRenderer, ExcelReportRenderer>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();
app.Run();
