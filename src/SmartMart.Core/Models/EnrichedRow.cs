namespace SmartMart.Core.Models;

public sealed record EnrichedRow(
    SaleRow Row,
    decimal LineRevenue,
    int Hour,
    DayOfWeek DayOfWeek);
