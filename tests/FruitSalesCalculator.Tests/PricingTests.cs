using FruitSalesCalculator.Pricing;
using FruitSalesCalculator.Pricing.Decorators;

namespace FruitSalesCalculator.Tests;

/// <summary>Covers the pricing strategies and discount decorators in isolation.</summary>
public class PricingTests
{
    [Theory]
    [InlineData(2.00, 1.5, 3.00)]   // Apple: 1.5 kg @ $2.00/kg
    [InlineData(5.00, 2.0, 10.00)]
    public void PerKilogramPricing_ChargesUnitPricePerKilogram(
        decimal unitPrice, decimal kilograms, decimal expected)
    {
        // Arrange
        var strategy = new PerKilogramPricing();

        // Act
        decimal price = strategy.CalculatePrice(unitPrice, kilograms);

        // Assert
        Assert.Equal(expected, price);
    }

    [Theory]
    [InlineData(0.30, 4, 1.20)]     // Banana: 4 items @ $0.30/item
    [InlineData(0.30, 0, 0.00)]
    public void PerItemPricing_ChargesUnitPricePerItem(
        decimal unitPrice, decimal items, decimal expected)
    {
        // Arrange
        var strategy = new PerItemPricing();

        // Act
        decimal price = strategy.CalculatePrice(unitPrice, items);

        // Assert
        Assert.Equal(expected, price);
    }

    [Fact]
    public void PerItemPricing_FractionalQuantity_ThrowsArgumentException()
    {
        // Arrange
        var strategy = new PerItemPricing();

        // Act
        Action act = () => strategy.CalculatePrice(0.30m, 2.5m);

        // Assert
        Assert.Throws<ArgumentException>(act);
    }

    [Fact]
    public void BulkDiscountDecorator_AtThreshold_NoDiscountApplied()
    {
        // Arrange - Cherry: 10% off only ABOVE 2 kg; exactly 2 kg pays full price
        var strategy = new BulkDiscountDecorator(new PerKilogramPricing(), thresholdQuantity: 2m, discountRate: 0.10m);

        // Act
        decimal price = strategy.CalculatePrice(5.00m, 2m);

        // Assert
        Assert.Equal(10.00m, price);
    }

    [Fact]
    public void BulkDiscountDecorator_AboveThreshold_AppliesDiscount()
    {
        // Arrange - Cherry: 3 kg @ $5.00/kg = $15.00, minus 10% = $13.50
        var strategy = new BulkDiscountDecorator(new PerKilogramPricing(), thresholdQuantity: 2m, discountRate: 0.10m);

        // Act
        decimal price = strategy.CalculatePrice(5.00m, 3m);

        // Assert
        Assert.Equal(13.50m, price);
    }

    [Fact]
    public void Decorators_CanBeStacked_DiscountsCompound()
    {
        // Arrange - seasonal 20% off on top of bulk 10% off: 15.00 * 0.90 * 0.80 = 10.80
        var strategy = new SeasonalDiscountDecorator(
            new BulkDiscountDecorator(new PerKilogramPricing(), thresholdQuantity: 2m, discountRate: 0.10m),
            discountRate: 0.20m);

        // Act
        decimal price = strategy.CalculatePrice(5.00m, 3m);

        // Assert
        Assert.Equal(10.80m, price);
    }

    [Fact]
    public void AnyStrategy_NegativeQuantity_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        var strategy = new PerKilogramPricing();

        // Act
        Action act = () => strategy.CalculatePrice(2.00m, -1m);

        // Assert
        Assert.Throws<ArgumentOutOfRangeException>(act);
    }
}
