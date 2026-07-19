namespace ReportPdfExcel.Api.Data;

public sealed class SalesReportDataSource : ISalesReportDataSource
{
    public IReadOnlyList<SaleRecord> GetSales() =>
    [
        new() { OrderDate = new DateOnly(2026, 1, 5), Region = "North America", SalesPerson = "Ava Patel", Product = "Enterprise Laptop", Quantity = 8, UnitPrice = 1450.00m },
        new() { OrderDate = new DateOnly(2026, 1, 8), Region = "Europe", SalesPerson = "Luca Rossi", Product = "Wireless Mouse", Quantity = 42, UnitPrice = 24.99m },
        new() { OrderDate = new DateOnly(2026, 1, 10), Region = "Asia Pacific", SalesPerson = "Mina Park", Product = "Mechanical Keyboard", Quantity = 18, UnitPrice = 79.50m },
        new() { OrderDate = new DateOnly(2026, 1, 12), Region = "North America", SalesPerson = "Ethan Brooks", Product = "4K Monitor", Quantity = 11, UnitPrice = 329.00m },
        new() { OrderDate = new DateOnly(2026, 1, 15), Region = "Europe", SalesPerson = "Sofia Klein", Product = "USB-C Dock", Quantity = 16, UnitPrice = 119.95m },
        new() { OrderDate = new DateOnly(2026, 1, 19), Region = "Middle East", SalesPerson = "Omar Rahman", Product = "Noise-Canceling Headset", Quantity = 13, UnitPrice = 189.00m },
        new() { OrderDate = new DateOnly(2026, 1, 22), Region = "Asia Pacific", SalesPerson = "Noah Tan", Product = "Portable SSD", Quantity = 25, UnitPrice = 139.99m },
        new() { OrderDate = new DateOnly(2026, 1, 27), Region = "North America", SalesPerson = "Isabella Reed", Product = "Webcam Pro", Quantity = 21, UnitPrice = 94.75m }
    ];
}
