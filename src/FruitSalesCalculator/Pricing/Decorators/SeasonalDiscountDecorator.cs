namespace FruitSalesCalculator.Pricing.Decorators;

/// <summary>
/// Applies a flat percentage discount regardless of quantity
/// (e.g. "summer sale: 20% off all bananas"). Because it is a decorator
/// it can stack with other decorators, such as the bulk discount.
/// </summary>
public sealed class SeasonalDiscountDecorator : PricingStrategyDecorator
{
    private readonly decimal _discountRate;

    public SeasonalDiscountDecorator(IPricingStrategy inner, decimal discountRate)
        : base(inner)
    {
        if (discountRate is < 0 or > 1)
        {
            throw new ArgumentOutOfRangeException(nameof(discountRate), "Discount rate must be between 0 and 1.");
        }

        _discountRate = discountRate;
    }

    public override decimal CalculatePrice(decimal unitPrice, decimal quantity)
    {
        return Inner.CalculatePrice(unitPrice, quantity) * (1m - _discountRate);
    }
}
