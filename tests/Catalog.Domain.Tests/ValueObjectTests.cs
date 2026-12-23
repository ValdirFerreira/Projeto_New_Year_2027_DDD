using Catalog.Domain.Common;
using Catalog.Domain.Products;

namespace Catalog.Domain.Tests;

public class ValueObjectTests
{
    [Fact]
    public void ProductName_ShouldBeEqual_WhenValuesMatch()
    {
        var left = ProductName.Create("Teclado");
        var right = ProductName.Create("Teclado");

        Assert.Equal(left, right);
    }

    [Fact]
    public void Money_ShouldRejectInvalidCurrency()
    {
        Assert.Throws<DomainException>(() => Money.Create(10m, "REAL"));
    }
}
