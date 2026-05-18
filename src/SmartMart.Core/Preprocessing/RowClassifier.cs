using SmartMart.Core.Models;

namespace SmartMart.Core.Preprocessing;

public sealed class RowClassifier
{
    private static readonly HashSet<string> OperationalDescriptions = new(StringComparer.OrdinalIgnoreCase)
    {
        "Manual", "POSTAGE", "DOTCOM POSTAGE", "AMAZON FEE", "Adjust bad debt",
        "SAMPLES", "CRUK Commission", "Bank Charges", "?", "??",
        "check", "damages", "lost", "found", "thrown away", "wet/rusty",
    };

    public Bucket Classify(SaleRow row)
    {
        var desc = row.Description?.Trim();

        if (string.IsNullOrWhiteSpace(desc) || OperationalDescriptions.Contains(desc))
        {
            return Bucket.Operational;
        }

        if (!string.IsNullOrEmpty(row.Invoice) &&
            row.Invoice.StartsWith("C", StringComparison.OrdinalIgnoreCase))
        {
            return Bucket.Cancellation;
        }
        
        if (row.Price <= 0m)
        {
            return Bucket.FreeOrSample;
        }

        if (row.Quantity <= 0)
        {
            return Bucket.Damaged;
        }

        return Bucket.Valid;
    }

    public IEnumerable<ClassifiedRow> Classify(IEnumerable<SaleRow> rows)
        => rows.Select(r => new ClassifiedRow(r, Classify(r)));
}