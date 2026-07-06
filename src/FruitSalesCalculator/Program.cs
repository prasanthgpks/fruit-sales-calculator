using FruitSalesCalculator.Catalog;
using FruitSalesCalculator.Domain;
using FruitSalesCalculator.Services;
using Microsoft.Extensions.DependencyInjection;

Console.WriteLine("=== Fruit Sales Calculator ===");
Console.WriteLine();

// Composition root: all wiring lives here, behind interfaces.
var services = new ServiceCollection()
    .AddSingleton<IFruitCatalog>(_ => InMemoryFruitCatalog.CreateDefault())
    .AddSingleton<IReceiptFormatter, PlainTextReceiptFormatter>()
    .BuildServiceProvider();

var catalog = services.GetRequiredService<IFruitCatalog>();
var formatter = services.GetRequiredService<IReceiptFormatter>();

var order = new Order()
    .AddLine(catalog.Get("Apple"), 1.5m)   // 1.5 kg  @ $2.00/kg              = $3.00
    .AddLine(catalog.Get("Banana"), 4m)    // 4 items @ $0.30/item            = $1.20
    .AddLine(catalog.Get("Cherry"), 3m);   // 3 kg    @ $5.00/kg, 10% off >2kg = $13.50

Console.WriteLine(formatter.Format(order));
