using SmartMart.Core.Models;
using SmartMart.Core.Preprocessing;
using Xunit;

namespace SmartMart.Core.Tests;

public class ProductCanonicalizerTests
{
    private static SaleRow R(string stockCode, string description) =>
        new("INV1", stockCode, description, 1, new DateTime(2010,1,1), 1m, "C", "UK");

    [Fact]
    public void Picks_Most_Frequent_Description_Per_StockCode()
    {
        var rows = new[]
        {
            R("85099B", "PACK OF 72 RETROSPOT CAKE CASES"),
            R("85099B", "PACK OF 72 RETROSPOT CAKE CASES"),
            R("85099B", "PACK OF 72 RETROSPOT CAKE CASES"),
            R("85099B", "PACK OF 72 RETRO SPOT CAKE CASES"),
        };

        var map = new ProductCanonicalizer().Build(rows);

        Assert.Equal("PACK OF 72 RETROSPOT CAKE CASES", map["85099B"]);
    }

    [Fact]
    public void Tie_Is_Broken_Deterministically_By_Ordinal_Order()
    {
        var rows = new[] { R("X", "BBB"), R("X", "AAA") };
        var map = new ProductCanonicalizer().Build(rows);
        Assert.Equal("AAA", map["X"]); // 'A' < 'B' under Ordinal
    }

    [Fact]
    public void Skips_Empty_StockCode_Or_Description()
    {
        var rows = new[] { R("", "Foo"), R("X", "") };
        var map = new ProductCanonicalizer().Build(rows);
        Assert.Empty(map);
    }
}