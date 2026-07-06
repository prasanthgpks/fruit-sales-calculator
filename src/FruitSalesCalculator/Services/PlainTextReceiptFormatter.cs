using System.Globalization;
using System.Text;
using FruitSalesCalculator.Domain;

namespace FruitSalesCalculator.Services;

/// <summary>Formats an order as an aligned plain-text receipt.</summary>
public sealed class PlainTextReceiptFormatter : IReceiptFormatter
{
    private static readonly CultureInfo Currency = CultureInfo.GetCultureInfo("en-US");

    public string Format(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);

        var sb = new StringBuilder();
        foreach (var line in order.Lines)
        {
            sb.AppendLine(string.Format(
                Currency,
                "{0,-8} x {1,5:0.##} {2,-4} =  {3,8:C}",
                line.Fruit.Name,
                line.Quantity,
                line.Fruit.PricingStrategy.Unit,
                line.LinePrice));
        }

        sb.AppendLine(new string('-', 38));
        sb.AppendLine(string.Format(Currency, "Total: {0:C}", order.CalculateTotal()));
        return sb.ToString();
    }
}
