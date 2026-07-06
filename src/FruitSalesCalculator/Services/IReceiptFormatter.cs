using FruitSalesCalculator.Domain;

namespace FruitSalesCalculator.Services;

/// <summary>Turns an order into printable text. Injected so it can be swapped (plain text, JSON, HTML...).</summary>
public interface IReceiptFormatter
{
    string Format(Order order);
}
