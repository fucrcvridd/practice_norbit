using System;
using System.Collections.Generic;

public sealed class OrderItem
{
    public OrderItem(string name, decimal price, int quantity)
    {
        Name = name;
        Price = price;
        Quantity = quantity;
    }

    public string Name { get; }
    public decimal Price { get; }
    public int Quantity { get; }
}
public sealed class OrderProcessedEventArgs : EventArgs
{
    public OrderProcessedEventArgs(
        int orderId,
        decimal total,
        int processedItemsCount,
        DateTimeOffset processedAt)
    {
        OrderId = orderId;
        Total = total;
        ProcessedItemsCount = processedItemsCount;
        ProcessedAt = processedAt;
    }
    public int OrderId { get; }
    public decimal Total { get; }
    public int ProcessedItemsCount { get; }
    public DateTimeOffset ProcessedAt { get; }
}
public delegate decimal ItemTotalCalculator(
    OrderItem item,
    decimal transformedUnitPrice);
public sealed class OrderProcessor
{
    public event EventHandler<OrderProcessedEventArgs>? OrderProcessed;
    public decimal Process(
        int orderId,
        IEnumerable<OrderItem> items,
        Predicate<OrderItem> shouldProcess,
        Func<decimal, decimal> transformPrice,
        ItemTotalCalculator calculateItemTotal,
        Action<string>? log = null)
    {
        if (orderId <= 0)
            throw new ArgumentOutOfRangeException(nameof(orderId), "Nomer zakaza dolzhen byt polozhitelnym");

        if (items == null)
            throw new ArgumentNullException(nameof(items));

        if (shouldProcess == null)
            throw new ArgumentNullException(nameof(shouldProcess));

        if (transformPrice == null)
            throw new ArgumentNullException(nameof(transformPrice));

        if (calculateItemTotal == null)
            throw new ArgumentNullException(nameof(calculateItemTotal));

        log?.Invoke($"Nachalo obrabotki zakaza #{orderId}");

        decimal itogo = 0m;
        int obrabotanoShtuk = 0;

        foreach (var tovar in items)
        {
            if (tovar == null)
                throw new ArgumentException("Poziciya zakaza ne mozhet byt null", nameof(items));

            if (tovar.Price < 0m)
                throw new ArgumentException($"Cena tovara '{tovar.Name}' ne mozhet byt otricatelnoi", nameof(items));

            if (tovar.Quantity <= 0)
                throw new ArgumentException($"Kolichestvo tovara '{tovar.Name}' dolzhno byt polozhitelnym", nameof(items));

            if (!shouldProcess(tovar))
            {
                log?.Invoke($"Tovar '{tovar.Name}' isklyuchen iz rascheta");
                continue;
            }

            decimal novayaCena = transformPrice(tovar.Price);
            log?.Invoke($"Cena tovara '{tovar.Name}' preobrazovana: {tovar.Price:F2} -> {novayaCena:F2}");

            decimal summaPozicii = calculateItemTotal(tovar, novayaCena);
            itogo += summaPozicii;
            obrabotanoShtuk++;

            log?.Invoke($"Raschet pozicii '{tovar.Name}' (x{tovar.Quantity}): {summaPozicii:F2}");
        }

        log?.Invoke($"Zavershenie obrabotki zakaza #{orderId}. Itogo: {itogo:F2}");

        var args = new OrderProcessedEventArgs(
            orderId: orderId,
            total: itogo,
            processedItemsCount: obrabotanoShtuk,
            processedAt: DateTimeOffset.Now);

        OnOrderProcessed(args);

        return itogo;
    }
    private void OnOrderProcessed(OrderProcessedEventArgs e)
    {
        var obrabotchiki = OrderProcessed;
        if (obrabotchiki == null)
            return;

        
        foreach (EventHandler<OrderProcessedEventArgs> obrabotchik in obrabotchiki.GetInvocationList())
        {
            try
            {
                obrabotchik(this, e);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Oshibka v obrabotchike sobytiya OrderProcessed: {ex.Message}");
            }
        }
    }
}
class Program
{
    static void Main()
    {
        var tovary = new List<OrderItem>
        {
            new OrderItem("Mylo", 120m, 2),
            new OrderItem("Paket", 10m, 1),
            new OrderItem("Kofe", 650m, 1)
        };

        var processor = new OrderProcessor();

     
        decimal skidkaProcent = 10m;
        int strokVLoge = 0;

 
        Predicate<OrderItem> nuzhnoSchitat = tovar => tovar.Name != "Paket";


        Func<decimal, decimal> primenitSkidku = cena => Math.Round(cena * (1m - skidkaProcent / 100m), 2);

   
        ItemTotalCalculator schitatPoziciyu = static (tovar, cenaZaShtuku) => cenaZaShtuku * tovar.Quantity;

       
        Action<string> zapisLoga = soobshenie =>
        {
            strokVLoge++;
            Console.WriteLine($"[LOG #{strokVLoge}] {soobshenie}");
        };
        zapisLoga += soobshenie =>
        {
          
            if (soobshenie.StartsWith("Zavershenie"))
                Console.WriteLine("[LOG-DOP] Zakaz doshel do finala");
        };


        EventHandler<OrderProcessedEventArgs> upavshiyPodpischik = (_, _) =>
            throw new InvalidOperationException("Upal vneshniy servis ucheta");

        EventHandler<OrderProcessedEventArgs> normalnyyPodpischik = (_, e) =>
            Console.WriteLine($"Sobytie: zakaz #{e.OrderId}, poziciy: {e.ProcessedItemsCount}, summa: {e.Total:F2}, vremya: {e.ProcessedAt:HH:mm:ss}");

        processor.OrderProcessed += upavshiyPodpischik;
        processor.OrderProcessed += normalnyyPodpischik;

        decimal itog = processor.Process(
            orderId: 101,
            items: tovary,
            shouldProcess: nuzhnoSchitat,
            transformPrice: primenitSkidku,
            calculateItemTotal: schitatPoziciyu,
            log: zapisLoga);

        Console.WriteLine($"Vozvrashchennyy itog zakaza: {itog:F2}");
        Console.WriteLine();

       
        processor.OrderProcessed -= upavshiyPodpischik;
        skidkaProcent = 0m;

        decimal vtoroyItog = processor.Process(
            orderId: 102,
            items: tovary,
            shouldProcess: nuzhnoSchitat,
            transformPrice: primenitSkidku,
            calculateItemTotal: schitatPoziciyu,
            log: zapisLoga);

        Console.WriteLine($"Vtoroy zakaz bez skidki: {vtoroyItog:F2}");
    }
}
