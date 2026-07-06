namespace FruitSalesCalculator.Pricing.Decorators;

/// <summary>
/// Decorator pattern base: wraps an inner strategy and lets subclasses
/// adjust the result. Discount logic is written once and composes with
/// any base strategy (per-kg, per-item, or even another decorator).
/// </summary>
public abstract class PricingStrategyDecorator : IPricingStrategy
{
    protected PricingStrategyDecorator(IPricingStrategy inner)
    {
        Inner = inner ?? throw new ArgumentNullException(nameof(inner));
    }

    protected IPricingStrategy Inner { get; }

    public string Unit => Inner.Unit;

    public abstract decimal CalculatePrice(decimal unitPrice, decimal quantity);
}
