namespace FruitSalesCalculator.Domain;

/// <summary>A single line in an order: a fruit and a quantity (kg or items).</summary>
public sealed record OrderLine(Fruit Fruit, decimal Quantity)
{
    public decimal LinePrice => Fruit.CalculatePrice(Quantity);
}

/// <summary>An order aggregates lines and totals itself.</summary>
public sealed class Order
{
    private readonly List<OrderLine> _lines = new();

    public IReadOnlyList<OrderLine> Lines => _lines;

    public Order AddLine(Fruit fruit, decimal quantity)
    {
        ArgumentNullException.ThrowIfNull(fruit);
        _lines.Add(new OrderLine(fruit, quantity));
        return this;
    }

    public decimal CalculateTotal() => _lines.Sum(line => line.LinePrice);
}
