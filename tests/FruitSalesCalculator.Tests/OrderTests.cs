using FruitSalesCalculator.Catalog;
using FruitSalesCalculator.Domain;
using FruitSalesCalculator.Services;

namespace FruitSalesCalculator.Tests;

/// <summary>Covers order totalling, the catalog, and receipt output end to end.</summary>
public class OrderTests
{
    private static Order BuildSampleOrder()
    {
        var catalog = InMemoryFruitCatalog.CreateDefault();
        return new Order()
            .AddLine(catalog.Get("Apple"), 1.5m)   // $3.00
            .AddLine(catalog.Get("Banana"), 4m)    // $1.20
            .AddLine(catalog.Get("Cherry"), 3m);   // $13.50
    }

    [Fact]
    public void CalculateTotal_SampleOrder_ReturnsExpectedTotal()
    {
        // Arrange
        var order = BuildSampleOrder();

        // Act
        decimal total = order.CalculateTotal();

        // Assert
        Assert.Equal(17.70m, total);
    }

    [Fact]
    public void CalculateTotal_EmptyOrder_ReturnsZero()
    {
        // Arrange
        var order = new Order();

        // Act
        decimal total = order.CalculateTotal();

        // Assert
        Assert.Equal(0m, total);
    }

    [Fact]
    public void Catalog_Get_IsCaseInsensitive()
    {
        // Arrange
        var catalog = InMemoryFruitCatalog.CreateDefault();

        // Act
        var fruit = catalog.Get("aPpLe");

        // Assert
        Assert.Equal("Apple", fruit.Name);
    }

    [Fact]
    public void Catalog_Get_UnknownFruit_ThrowsKeyNotFoundException()
    {
        // Arrange
        var catalog = InMemoryFruitCatalog.CreateDefault();

        // Act
        Action act = () => catalog.Get("Durian");

        // Assert
        Assert.Throws<KeyNotFoundException>(act);
    }

    [Fact]
    public void Catalog_RegisteredFruit_WorksWithExistingStrategies()
    {
        // Arrange - a new fruit is pure configuration, no new classes
        var catalog = InMemoryFruitCatalog.CreateDefault();
        catalog.Register(new Fruit("Mango", 3.50m, new Pricing.PerKilogramPricing()));

        // Act
        var order = new Order().AddLine(catalog.Get("Mango"), 2m);

        // Assert
        Assert.Equal(7.00m, order.CalculateTotal());
    }

    [Fact]
    public void ReceiptFormatter_IncludesEveryLineAndTotal()
    {
        // Arrange
        var order = BuildSampleOrder();
        var formatter = new PlainTextReceiptFormatter();

        // Act
        string receipt = formatter.Format(order);

        // Assert
        Assert.Contains("Apple", receipt);
        Assert.Contains("Banana", receipt);
        Assert.Contains("Cherry", receipt);
        Assert.Contains("Total: $17.70", receipt);
    }
}
