namespace SmartMart.Core.Models;

/// <summary>
/// One row of the Online Retail II dataset, typed.
/// </summary>
public sealed record SaleRow(
    string Invoice,
    string StockCode,
    string Description,
    int Quantity,
    DateTime InvoiceDate,
    decimal Price,
    string? CustomerID,
    string Country);