# Fruit Sales Calculator

A small, extensible system for a fruit shop that calculates the price of fruit orders, where different
fruits can use different pricing models (per kilogram, per item, with discount rules).

Built with **C# / .NET 9**, tested with **xUnit**.

## Running

```bash
# run the demo (prices the sample order and prints a receipt)
dotnet run --project src/FruitSalesCalculator

# run the unit tests
dotnet test
```

Output:

```
Apple    x   1.5 kg   =     $3.00
Banana   x     4 item =     $1.20
Cherry   x     3 kg   =    $13.50
--------------------------------------
Total: $17.70
```

## Assumptions

- **Currency**: single currency (USD for display); all money uses `decimal`, the correct C# type for
  currency (`double` accumulates binary rounding errors on values like 0.30).
- **Discount boundary**: "more than 2 kg" is exclusive — exactly 2 kg of cherries gets *no* discount;
  anything above does.
- **Quantities**: must be non-negative. Weight-priced fruit accepts fractional quantities (1.5 kg);
  item-priced fruit must be ordered in whole units (you can't buy 2.5 bananas).
- **Discounts** are percentage-based (a rate between 0 and 1) and, when stacked, compound
  multiplicatively.
- **Catalog**: fruit names are unique and case-insensitive; the catalog is seeded in code
  (in-memory) for this exercise.
- An unknown fruit or an invalid quantity is a caller error and throws a descriptive exception.

## Scope

**In scope:** the pricing domain — fruits, pricing strategies, discounts, orders, totals, and a printable
receipt, all covered by unit tests.

**Out of scope (deliberately):** persistence, user input/UI, currency conversion, tax, and concurrency.
The design leaves seams for these (see *Extending the system*), but implementing them would add noise
without demonstrating more about the core problem.

## Approach

I started from the observation that **a fruit and the way it is priced are two different concepts that
vary independently**. Cherries aren't inherently "bulk-discounted" — that's this season's policy. So the
design separates them:

- `Fruit` is immutable data: a name, a base price, and a pricing strategy it delegates to.
- Pricing behaviour lives behind `IPricingStrategy`, with one small class per pricing model.
- Discounts are *modifiers of* a pricing scheme, not schemes themselves, so they wrap strategies rather
  than duplicate them.
- `Order` aggregates lines and totals itself; a receipt formatter turns it into text.
- The catalog is the single place that knows how each fruit is assembled; the composition root
  (`Program.cs`) wires everything behind interfaces.

The result: the code most likely to change (pricing rules, the fruit range) can change **by addition**,
never by editing existing classes — the Open/Closed Principle.

### Project layout

```
src/FruitSalesCalculator/
├── Pricing/                  # IPricingStrategy + PerKilogram / PerItem strategies
│   └── Decorators/           # BulkDiscountDecorator, SeasonalDiscountDecorator
├── Domain/                   # Fruit, Order, OrderLine
├── Catalog/                  # IFruitCatalog + InMemoryFruitCatalog
├── Services/                 # IReceiptFormatter + plain-text implementation
└── Program.cs                # composition root (DI container wiring)

tests/FruitSalesCalculator.Tests/
├── PricingTests.cs           # strategies and decorators in isolation
└── OrderTests.cs             # order totals, catalog, receipt end to end
```

## Design patterns used, and why

### Strategy — `IPricingStrategy`

The core requirement is that pricing varies independently of fruit type. Strategy makes each pricing
model an interchangeable, individually testable object:

```csharp
var apple  = new Fruit("Apple",  2.00m, new PerKilogramPricing());
var banana = new Fruit("Banana", 0.30m, new PerItemPricing());
```

A new pricing model (e.g. buy-one-get-one-free) is one new class implementing one small interface —
zero changes to `Fruit`, `Order`, or any existing strategy.

### Decorator — `BulkDiscountDecorator`, `SeasonalDiscountDecorator`

Discounts wrap any base strategy and can stack. The cherry rule is pure composition:

```csharp
// $5.00/kg with 10% off above 2 kg
new BulkDiscountDecorator(new PerKilogramPricing(), thresholdQuantity: 2m, discountRate: 0.10m)

// discounts stack: summer sale on top of the bulk discount
new SeasonalDiscountDecorator(bulkDiscounted, discountRate: 0.20m)
```

This means discount logic is written **once** and works with every pricing model — including ones that
don't exist yet. Without it, "per-item with bulk discount" and "per-kg with bulk discount" would each
need their own hybrid class.

### Factory / registry — `InMemoryFruitCatalog`

One place knows how each fruit is assembled from a price and a composed strategy. Consumers ask by name
(`catalog.Get("Cherry")`) and never construct pricing chains themselves. Strictly speaking it's a
registry of pre-built immutable fruits with a static factory method (`CreateDefault`) — it serves the
Factory pattern's purpose (centralised creation knowledge) while sharing instances safely, because
`Fruit` is immutable.

### Dependency injection

`Program.cs` is a composition root using `Microsoft.Extensions.DependencyInjection`: the catalog and the
receipt formatter are registered behind interfaces, mirroring how this domain would be wired inside an
ASP.NET Core service, and making every seam mockable in tests.

## Testing

13 xUnit tests, all in explicit **Arrange / Act / Assert** style, focused on behaviour that matters:

- Each pricing method produces correct prices (data-driven via `[Theory]`).
- The discount boundary: exactly 2 kg of cherries pays full price; 3 kg gets 10% off ($13.50).
- Decorator stacking compounds correctly (15.00 × 0.90 × 0.80 = 10.80).
- Invalid input is rejected: negative quantities, fractional item counts, unknown fruit.
- The full order totals correctly ($17.70) and the receipt includes every line and the total.

## Extending the system

| Requirement | Change needed |
|---|---|
| New fruit (mango, $3.50/kg) | One `Register()` call in the catalog — no new classes |
| New pricing model (e.g. buy-one-get-one-free) | One new `IPricingStrategy` implementation + tests |
| New discount type (loyalty, happy hour) | One new decorator — instantly composable with everything |
| Prices from a database or config file | New `IFruitCatalog` implementation; consumers untouched |
| JSON receipts / API output | New `IReceiptFormatter`; swap one DI registration |
| Expose over HTTP | The domain drops into an ASP.NET Core app unchanged; the composition root moves to `Program.cs` of the web host |
