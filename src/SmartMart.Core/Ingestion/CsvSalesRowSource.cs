using System.Globalization;
using Microsoft.Data.Analysis;
using SmartMart.Core.Models;

namespace SmartMart.Core.Ingestion;

public sealed class CsvSalesRowSource(string csvPath) : ISalesRowSource
{
    private readonly string _csvPath = csvPath;

    public IEnumerable<SaleRow> Read()
    {
        var schema = new[]
        {
            typeof(string), typeof(string), typeof(string), typeof(int),
            typeof(string), typeof(float),  typeof(string), typeof(string),
        };

        var df = DataFrame.LoadCsv(_csvPath, header: true, dataTypes: schema);

        var invoice  = (StringDataFrameColumn)df["Invoice"];
        var stock    = (StringDataFrameColumn)df["StockCode"];
        var desc     = (StringDataFrameColumn)df["Description"];
        var qty      = (PrimitiveDataFrameColumn<int>)df["Quantity"];
        var date     = (StringDataFrameColumn)df["InvoiceDate"];
        var price    = (PrimitiveDataFrameColumn<float>)df["Price"];
        var customer = (StringDataFrameColumn)df["CustomerID"];
        var country  = (StringDataFrameColumn)df["Country"];

        int n = (int)df.Rows.Count;
        for (int i = 0; i < n; i++)
        {
            DateTime parsedDate = default;
            if (date[i] is not null)
                DateTime.TryParse(date[i], CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedDate);

            yield return new SaleRow(
                Invoice:     invoice[i] ?? "",
                StockCode:   stock[i] ?? "",
                Description: desc[i] ?? "",
                Quantity:    qty[i] ?? 0,
                InvoiceDate: parsedDate,
                Price:       (decimal)(price[i] ?? 0f),
                CustomerID:  string.IsNullOrWhiteSpace(customer[i]) ? null : customer[i],
                Country:     country[i] ?? "");
        }
    }
}