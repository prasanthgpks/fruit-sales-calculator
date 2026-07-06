namespace FruitSalesCalculator.Pricing;

/// <summary>
/// Strategy pattern: a pricing rule is an interchangeable behaviour.
/// New pricing models are added by implementing this interface -
/// no existing code changes (Open/Closed Principle).
/// </summary>
public interface IPricingStrategy
{
    /// <summary>Display name of the unit this strategy prices by (e.g. "kg", "item").</summary>
    string Unit { get; }

    /// <summary>Calculates the price for a quantity at the given unit price.</summary>
    decimal CalculatePrice(decimal unitPrice, decimal quantity);
}
