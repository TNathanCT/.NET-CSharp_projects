var numbers = new List<int> { 1, 8, 3, 12 };
var names = new List<string> { "Potion", "Axe", "Shield" };

Console.WriteLine(string.Join(", ", Filter(numbers, x => x > 5)));
Console.WriteLine(string.Join(", ", Filter(names, x => x.Length > 3)));

static List<T> Filter<T>(List<T> items, Func<T, bool> condition)
{
    var result = new List<T>();
    foreach (var item in items)
    {
        if  (condition(item)) 
        {
            result.Add(item);
        }
    }
    return result;

}
//Show all number over 5
//Show all text with over 3 characters
//Expected: 8, 12 then Potion, Shield. You call condition like any other method.
