using FruitSalesCalculator.Pricing;

namespace FruitSalesCalculator.Domain;

/// <summary>Fruit: immutable data plus a composed pricing strategy.</summary>
public sealed class Fruit
{
    public Fruit(string name, decimal basePrice, IPricingStrategy pricingStrategy)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Fruit name is required.", nameof(name));
        }
        if (basePrice < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(basePrice), "Base price cannot be negative.");
        }

        Name = name;
        BasePrice = basePrice;
        PricingStrategy = pricingStrategy ?? throw new ArgumentNullException(nameof(pricingStrategy));
    }

    public string Name { get; }

    public decimal BasePrice { get; }

    public IPricingStrategy PricingStrategy { get; }

    public decimal CalculatePrice(decimal quantity) =>
        PricingStrategy.CalculatePrice(BasePrice, quantity);
}
