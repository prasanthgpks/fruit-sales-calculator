namespace FruitSalesCalculator.Pricing;

internal static class Guard
{
    public static void NonNegative(decimal quantity)
    {
        if (quantity < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity cannot be negative.");
        }
    }
}
