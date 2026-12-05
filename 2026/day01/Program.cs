using System.Collections.Immutable;

var ids = File.ReadAllLines("input")
    .Select(int.Parse)
    .GroupBy(x => x)
    .OrderByDescending(x => x.Count())
    .ToImmutableArray();

int result1 = ids.Take(3).Select(x => x.Key).Aggregate((a, b) => a * b);
int result2 = ids.TakeLast(3).Select(x => x.Key).Aggregate((a, b) => a * b);

Console.WriteLine($"{result1}");
Console.WriteLine($"{result2}");
