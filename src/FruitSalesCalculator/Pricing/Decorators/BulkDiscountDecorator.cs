namespace FruitSalesCalculator.Pricing.Decorators;

/// <summary>
/// Applies a percentage discount when the ordered quantity exceeds a threshold.
/// Example: cherries at $5.00/kg with 10% off above 2 kg is simply
/// new BulkDiscountDecorator(new PerKilogramPricing(), 2m, 0.10m).
/// </summary>
public sealed class BulkDiscountDecorator : PricingStrategyDecorator
{
    private readonly decimal _thresholdQuantity;
    private readonly decimal _discountRate;

    public BulkDiscountDecorator(IPricingStrategy inner, decimal thresholdQuantity, decimal discountRate)
        : base(inner)
    {
        if (thresholdQuantity < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(thresholdQuantity));
        }
        if (discountRate is < 0 or > 1)
        {
            throw new ArgumentOutOfRangeException(nameof(discountRate), "Discount rate must be between 0 and 1.");
        }

        _thresholdQuantity = thresholdQuantity;
        _discountRate = discountRate;
    }

    public override decimal CalculatePrice(decimal unitPrice, decimal quantity)
    {
        decimal basePrice = Inner.CalculatePrice(unitPrice, quantity);
        return quantity > _thresholdQuantity
            ? basePrice * (1m - _discountRate)
            : basePrice;
    }
}
