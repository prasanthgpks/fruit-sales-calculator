using FruitSalesCalculator.Domain;
using FruitSalesCalculator.Pricing;
using FruitSalesCalculator.Pricing.Decorators;

namespace FruitSalesCalculator.Catalog;

/// <summary>
/// The one place that knows how to assemble each fruit from a base price and
/// a composed pricing strategy. Adding a fruit is a single Register(...) call.
/// </summary>
public sealed class InMemoryFruitCatalog : IFruitCatalog
{
    private readonly Dictionary<string, Fruit> _fruits = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Creates a catalog pre-loaded with the shop's standard range.</summary>
    public static InMemoryFruitCatalog CreateDefault()
    {
        var catalog = new InMemoryFruitCatalog();

        catalog.Register(new Fruit("Apple", 2.00m, new PerKilogramPricing()));
        catalog.Register(new Fruit("Banana", 0.30m, new PerItemPricing()));
        catalog.Register(new Fruit("Cherry", 5.00m,
            new BulkDiscountDecorator(new PerKilogramPricing(), thresholdQuantity: 2m, discountRate: 0.10m)));

        return catalog;
    }

    public void Register(Fruit fruit)
    {
        ArgumentNullException.ThrowIfNull(fruit);
        _fruits[fruit.Name] = fruit;
    }

    public Fruit Get(string name)
    {
        if (!TryGet(name, out var fruit))
        {
            throw new KeyNotFoundException($"Fruit '{name}' is not in the catalog.");
        }
        return fruit;
    }

    public bool TryGet(string name, out Fruit fruit)
    {
        return _fruits.TryGetValue(name, out fruit!);
    }

    public IReadOnlyCollection<Fruit> All => _fruits.Values;
}
