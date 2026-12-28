var inventory = new Inventory();
inventory.Add("Potion", 3);
inventory.Add("Sword", 1);
inventory.Add("Potion", 2);

Console.WriteLine(inventory.GetQuantity("Potion"));
Console.WriteLine(inventory.GetQuantity("Shield"));
Console.WriteLine(inventory.Remove("Potion", 4));
Console.WriteLine(inventory.Remove("Potion", 4));
Console.WriteLine(inventory.Remove("Sword", 1));
inventory.Add("Shield", 1);
inventory.Add("Arrow", 20);

foreach (var item in inventory.GetItems())
    Console.WriteLine($"{item.Name}: {item.Quantity}");

try
{
    inventory.Add("Potion", 0);
}
catch (ArgumentOutOfRangeException)
{
    Console.WriteLine("Rejected");
}

public record InventoryItem(string Name, int Quantity);

public class Inventory
{
    private readonly Dictionary<string, int> _items = new();

    public void Add(string name, int quantity)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);
        if (_items.ContainsKey(name))
        {
            _items[name] += quantity;
        }
        else
        {
            _items.Add(name, quantity);
        }
    }

    public bool Remove(string name, int quantity)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);

        if (_items.ContainsKey(name) && _items[name] - quantity >= 0)
        {
            _items[name] -= quantity;
            if (_items[name] == 0)
            {
                //looked up how to remove
                _items.Remove(name);
            }
            return true;
        }
        return false;
    }



    public int GetQuantity(string name)
    {
        return _items.TryGetValue(name, out var quantity) ? quantity : 0;
        /*
        if (_items.ContainsKey(name))
        {
            return _items[name];
        }
        return 0;
        */
    }


    public List<InventoryItem> GetItems()
    {
        List<InventoryItem> inventoryList = new List<InventoryItem>();

        foreach (var obj in _items)
        {
            inventoryList.Add(new InventoryItem(obj.Key, obj.Value));
        }
        //double checked the Sort()
        //inventoryList.Sort();

        return inventoryList.OrderBy(item => item.Name).ToList();



       //return inventoryList;
    }
}
