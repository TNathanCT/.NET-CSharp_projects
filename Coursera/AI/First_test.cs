using System.Collections.Generic;


var processor = new OrderProcessor();
processor.AddOrder(new Order(1, "Ana", 120m));
processor.AddOrder(new Order(2, "Ben", 40m));
processor.AddOrder(new Order(3, "Ana", 30m));
processor.AddOrder(new Order(4, "Cara", 200m));

TryAdd(new Order(4, "Dan", 10m)); // ID already used
TryAdd(new Order(5, "Dan", -5m)); // bad total
TryAdd(new Order(6, "", 10m));    // no name

Console.WriteLine($"Revenue: {processor.GetRevenue()}");

foreach (var c in processor.GetTopCustomers(2))
    Console.WriteLine($"{c.Customer}: {c.TotalSpend}");

foreach (var o in processor.GetOrdersOver(100m))
    Console.WriteLine($"Order {o.Id}: {o.Total}");

var timer = System.Diagnostics.Stopwatch.StartNew();
int[] shipped = await processor.ShipAllAsync();
Console.WriteLine($"Shipped: {string.Join(", ", shipped)}");
Console.WriteLine($"{timer.ElapsedMilliseconds} ms");

void TryAdd(Order order)
{
    try { processor.AddOrder(order); }
    catch (ArgumentException) { Console.WriteLine($"Rejected order {order.Id}"); }
}




public record Order(int Id, string Customer, decimal Total);
public record CustomerSpend(string Customer, decimal TotalSpend);




public class OrderProcessor
{
    private readonly List<Order> _orders = new();

    public void AddOrder(Order order) {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(order.Total);
        ArgumentException.ThrowIfNullOrWhiteSpace(order.Customer);

        //Looked this line up
        if (_orders.Any(n => n.Id == order.Id))
        {
            throw new ArgumentException("Id Already taken");
        }

        _orders.Add(order);
        //ArgumentException(_orders.Any(n => n.Id == order.Id));

    }
    public decimal GetRevenue(){
        decimal totalrevenue = 0;

        foreach (var obj in _orders)
        {
            totalrevenue += obj.Total;
        }
        return totalrevenue;
    }


    public List<CustomerSpend> GetTopCustomers(int howMany)
    {

        return _orders
            .GroupBy(o => o.Customer)                                        // what makes orders belong together?
            .Select(g => new CustomerSpend(g.Key, g.Sum(o => o.Total)))    // what are we adding up?
            .OrderByDescending(c => c.TotalSpend)                              // c is now a CustomerSpend
            .Take(howMany)
            .ToList();
    }






    public List<Order> GetOrdersOver(decimal amount)
    {
        return _orders
            .Where(o => o.Total > amount)               // which orders do we keep?
            .OrderByDescending(o => o.Total)   // sorted by what?
            .ToList();
    }

    public async Task<int[]> ShipAllAsync()
    {
        var tasks = _orders.Select(o => ShipAsync(o)); // each order becomes a task
        return await Task.WhenAll(tasks);              // wait for them all
    }

    // Leave this one as it is
    private static async Task<int> ShipAsync(Order order)
    {
        await Task.Delay(500);
        return order.Id;
    }
}


/*
Rules

AddOrder throws an ArgumentException if the ID is already used, the total is zero or less, or the name is empty.
GetOrdersOver returns the highest total first.
ShipAllAsync ships every order at the same time.

*/


/*
Rejected order 4
Rejected order 5
Rejected order 6
Revenue: 390
Cara: 200
Ana: 150
Order 4: 200
Order 1: 120
Shipped: 1, 2, 3, 4
(a little over 500 ms)
*/
