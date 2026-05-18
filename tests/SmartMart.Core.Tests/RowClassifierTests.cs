using SmartMart.Core.Models;
using SmartMart.Core.Preprocessing;
using Xunit;

namespace SmartMart.Core.Tests;

public class RowClassifierTests
{
    private static SaleRow Row(
        string invoice = "489434",
        string stockCode = "85123A",
        string description = "WHITE HANGING HEART T-LIGHT HOLDER",
        int quantity = 6,
        decimal price = 2.55m) =>
        new(invoice, stockCode, description, quantity,
            new DateTime(2010, 1, 5, 10, 30, 0), price, "12345", "United Kingdom");

    private readonly RowClassifier _sut = new();

    [Fact]
    public void Normal_Sale_Is_Valid() =>
        Assert.Equal(Bucket.Valid, _sut.Classify(Row()));

    [Fact]
    public void Invoice_Starting_With_C_Is_Cancellation() =>
        Assert.Equal(Bucket.Cancellation, _sut.Classify(Row(invoice: "C489449", quantity: -6)));

    [Theory]
    [InlineData("Manual")]
    [InlineData("POSTAGE")]
    [InlineData("DOTCOM POSTAGE")]
    [InlineData("?")]
    [InlineData("")]
    [InlineData("   ")]
    public void Operational_Description_Is_Operational(string description) =>
        Assert.Equal(Bucket.Operational, _sut.Classify(Row(description: description)));

    [Fact]
    public void Zero_Price_Is_FreeOrSample() =>
        Assert.Equal(Bucket.FreeOrSample, _sut.Classify(Row(price: 0m)));

    [Fact]
    public void Negative_Quantity_Without_C_Prefix_Is_Damaged() =>
        Assert.Equal(Bucket.Damaged, _sut.Classify(Row(quantity: -1)));

    [Fact]
    public void Operational_Wins_Over_Cancellation() =>
        // "Manual" with a C-prefix invoice should still be Operational
        Assert.Equal(Bucket.Operational,
            _sut.Classify(Row(invoice: "C999", description: "Manual", quantity: -1)));
}