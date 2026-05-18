using SmartMart.Core.Models;

namespace SmartMart.Core.Preprocessing;

public sealed class FeatureBuilder
{
    public EnrichedRow Enrich(SaleRow row) => new(
        Row:         row,
        LineRevenue: row.Quantity * row.Price,
        Hour:        row.InvoiceDate.Hour,
        DayOfWeek:   row.InvoiceDate.DayOfWeek);

    public IEnumerable<EnrichedRow> Enrich(IEnumerable<SaleRow> rows)
        => rows.Select(Enrich);
}