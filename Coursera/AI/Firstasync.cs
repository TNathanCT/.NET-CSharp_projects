var timer = System.Diagnostics.Stopwatch.StartNew();

var profile =FetchAsync("Profile");
var scores = FetchAsync("Scores");
var friends = FetchAsync("Friends");

string[] results = await Task.WhenAll(profile, scores, friends);


Console.WriteLine(string.Join(", ",results));
Console.WriteLine($"{timer.ElapsedMilliseconds} ms");

static async Task<string> FetchAsync(string name)
{
    await Task.Delay(1000); // pretend this is a web request
    return $"{name} loaded";
}
