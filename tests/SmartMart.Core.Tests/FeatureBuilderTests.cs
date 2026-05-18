using SmartMart.Core.Models;
using SmartMart.Core.Preprocessing;
using Xunit;

namespace SmartMart.Core.Tests;

public class FeatureBuilderTests
{
    private readonly FeatureBuilder _sut = new();

    [Fact]
    public void LineRevenue_Is_Quantity_Times_Price()
    {
        var row = new SaleRow("I", "S", "D", 6, new DateTime(2010, 1, 5, 14, 0, 0), 2.55m, "C", "UK");
        Assert.Equal(15.30m, _sut.Enrich(row).LineRevenue);
    }

    [Fact]
    public void Hour_And_DayOfWeek_Are_Extracted()
    {
        var row = new SaleRow("I", "S", "D", 1, new DateTime(2010, 1, 5, 14, 30, 0), 1m, "C", "UK");
        var e = _sut.Enrich(row);
        Assert.Equal(14, e.Hour);
        Assert.Equal(DayOfWeek.Tuesday, e.DayOfWeek); // 2010-01-05 was a Tuesday
    }
}