namespace FruitSalesCalculator.Pricing;

/// <summary>Weight-based pricing: unit price multiplied by kilograms.</summary>
public sealed class PerKilogramPricing : IPricingStrategy
{
    public string Unit => "kg";

    public decimal CalculatePrice(decimal unitPrice, decimal quantity)
    {
        Guard.NonNegative(quantity);
        return unitPrice * quantity;
    }
}
