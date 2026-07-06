using FruitSalesCalculator.Domain;

namespace FruitSalesCalculator.Catalog;

/// <summary>
/// Catalog abstraction (factory/registry): callers ask for fruit by name and
/// never construct fruit or pricing strategies themselves. Swapping this for
/// a database- or config-backed catalog requires no changes to consumers.
/// </summary>
public interface IFruitCatalog
{
    Fruit Get(string name);

    bool TryGet(string name, out Fruit fruit);

    IReadOnlyCollection<Fruit> All { get; }
}
