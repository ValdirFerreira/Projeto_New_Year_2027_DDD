using Catalog.Domain.Common;
using Catalog.Domain.Products;

namespace Catalog.Domain.Tests;

public class ProductTests
{
    [Fact]
    public void Create_ShouldRaiseProductCreated_WhenDataIsValid()
    {
        var product = Product.Create("Notebook Ultra", "Uso profissional", 3500m, 5, "user-1");

        Assert.Equal("Notebook Ultra", product.Name.Value);
        Assert.Equal(3500m, product.Price.Amount);
        Assert.Equal("BRL", product.Price.Currency);
        Assert.True(product.IsActive);
        Assert.Single(product.DomainEvents);
    }

    [Theory]
    [InlineData("")]
    [InlineData("AB")]
    public void Create_ShouldFail_WhenNameIsInvalid(string name)
    {
        var exception = Assert.Throws<DomainException>(() =>
            Product.Create(name, "desc", 10m, 1, "user-1"));

        Assert.Contains("nome", exception.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Create_ShouldFail_WhenPriceIsNegative()
    {
        Assert.Throws<DomainException>(() =>
            Product.Create("Mouse", "desc", -1m, 1, "user-1"));
    }

    [Fact]
    public void Create_ShouldFail_WhenStockIsNegative()
    {
        Assert.Throws<DomainException>(() =>
            Product.Create("Mouse", "desc", 10m, -2, "user-1"));
    }

    [Fact]
    public void Deactivate_ShouldBlockFurtherUpdates()
    {
        var product = Product.Create("Mouse", "desc", 10m, 1, "user-1");
        product.Deactivate();

        Assert.False(product.IsActive);
        Assert.Throws<DomainException>(() => product.UpdateDetails("Mouse 2", "nova", 12m, 2));
    }
}
