using SmartMart.Core.Models;

namespace SmartMart.Core.Preprocessing;

/// <summary>
/// Builds a StockCode -> canonical Description map by taking the mode
/// (most frequent description) per stock code. Resolves typos like
/// "RETROSPOT" vs "RETRO SPOT" to a single representative.
/// </summary>
public sealed class ProductCanonicalizer
{
    public IReadOnlyDictionary<string, string> Build(IEnumerable<SaleRow> rows)
    {
        var freq = new Dictionary<string, Dictionary<string, int>>(StringComparer.OrdinalIgnoreCase);

        foreach (var row in rows)
        {
            if (string.IsNullOrWhiteSpace(row.StockCode) || string.IsNullOrWhiteSpace(row.Description))
                continue;
            
            if (!freq.TryGetValue(row.StockCode, out var descCounts))
            {
                descCounts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
                freq[row.StockCode] = descCounts;
            }
            descCounts[row.Description] = descCounts.GetValueOrDefault(row.Description, 0) + 1;
        }

        return freq.ToDictionary(
            kv => kv.Key,
            kv => kv.Value.OrderByDescending(p => p.Value)
                          .ThenBy(p => p.Key, StringComparer.Ordinal) // deterministic tie-break
                          .First().Key,
            StringComparer.OrdinalIgnoreCase);
    }

}