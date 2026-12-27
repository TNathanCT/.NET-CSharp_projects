using System.Collections.Generic;



var orders = new List<Order>
{
    new(1, 50m), new(2, 200m), new(1, 100m),
    new(30, 75m), new(4, 500m), new(2, 10m)
};

foreach (var customer in GetTopCustomers(orders))
    Console.WriteLine($"Customer {customer.CustomerId}: {customer.TotalSpend}");

static List<CustomerSpend> GetTopCustomers(List<Order> orders)
{
    Dictionary<int, decimal> tempdictionary = new Dictionary<int, decimal>();

    foreach (var order in orders)
    {
        if (!tempdictionary.ContainsKey(order.CustomerId))
        {
            tempdictionary.Add(order.CustomerId, order.Total);
        }
        else
        {
            tempdictionary[order.CustomerId] += order.Total;
        }
    }
    var ordereddictionaryList = tempdictionary.OrderByDescending(x => x.Value).Take(3).ToList();



    List<CustomerSpend> listofspending = new List<CustomerSpend>();
   // for (int i = 1; i < tempdictionary.Count; i++)
   // {
   //     listofspending.Add(new CustomerSpend(i, tempdictionary[i]));
   // }

   foreach(var key in ordereddictionaryList){
        listofspending.Add(new CustomerSpend(key.Key, key.Value));
    }


    /*so the initial idea didn't work, because I hadn't realise that customerId was repeating itself. I still left the previous thoughts in.
    //sort by total
    //I had to research what records are
    //I then decided to convert to dictionary first - had to research that.

    //This next line took forever to find
    tempdictionary = orders.OrderBy(x => x.Total).ToDictionary(c => c.CustomerId, c => c.Total);


    List<CustomerSpend> listofspending = new List<CustomerSpend>();

    //Likewise I had to research record types more to assign this
    for (int i = 0; i < tempdictionary.Count; i++)
    {
        listofspending.Add(new CustomerSpend(i, tempdictionary[i]));
    }


    //System.ArgumentException: An item with the same key has already been added.
    //The error above kept coming up, so that wasn't the right solution

    */
    return listofspending;

}

public record Order(int CustomerId, decimal Total);
public record CustomerSpend(int CustomerId, decimal TotalSpend);
