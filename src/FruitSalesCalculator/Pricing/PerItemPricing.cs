namespace FruitSalesCalculator.Pricing;

/// <summary>Count-based pricing: unit price multiplied by a whole number of items.</summary>
public sealed class PerItemPricing : IPricingStrategy
{
    public string Unit => "item";

    public decimal CalculatePrice(decimal unitPrice, decimal quantity)
    {
        Guard.NonNegative(quantity);
        if (quantity != decimal.Truncate(quantity))
        {
            throw new ArgumentException("Item-priced fruit must be ordered in whole units.", nameof(quantity));
        }
        return unitPrice * quantity;
    }
}
