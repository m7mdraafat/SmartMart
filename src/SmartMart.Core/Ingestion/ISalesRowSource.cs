using SmartMart.Core.Models;

namespace SmartMart.Core.Ingestion;

public interface ISalesRowSource
{
    IEnumerable<SaleRow> Read();
}