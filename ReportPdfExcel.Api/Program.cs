using QuestPDF.Infrastructure;
using ReportPdfExcel.Api.Abstractions;
using ReportPdfExcel.Api.Builders;
using ReportPdfExcel.Api.Data;
using ReportPdfExcel.Api.Renderers;

var builder = WebApplication.CreateBuilder(args);

QuestPDF.Settings.License = LicenseType.Community;

const string AngularClientCorsPolicy = "AngularClient";

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
    options.AddPolicy(AngularClientCorsPolicy, policy =>
    {
        policy
            .WithOrigins(
                "http://localhost:4200",
                "https://localhost:4200",
                "http://127.0.0.1:4200",
                "https://127.0.0.1:4200")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .WithExposedHeaders("Content-Disposition");
    });
});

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

app.UseCors(AngularClientCorsPolicy);
app.UseAuthorization();
app.MapControllers();
app.Run();
