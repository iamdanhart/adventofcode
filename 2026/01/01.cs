#:project ../Helpers.csproj

using System.ComponentModel;
using System.Diagnostics;

// Maps each number in the input to how many times it appears.
Dictionary<int, int> Parse(string[] lines)
{
    Dictionary<int, int> counts = new();
    foreach (string line in lines)
    {
        if (int.TryParse(line, out int number))
        {
            counts[number] = counts.GetValueOrDefault(number) + 1;
        }
    }
    return counts;
}

// Product of the three numbers with the highest/lowest counts; ties go to the smaller number.
long Solve(Dictionary<int, int> counts, ListSortDirection direction)
{
    var ordered = direction == ListSortDirection.Ascending
        ? counts.OrderBy(x => x.Value)
        : counts.OrderByDescending(x => x.Value);

    var top3 = ordered.ThenBy(x => x.Key).Take(3);

    return top3.Aggregate(1L, (acc, pair) => acc * pair.Key);
}

long Part1(Dictionary<int, int> counts) => Solve(counts, ListSortDirection.Descending);

long Part2(Dictionary<int, int> counts) => Solve(counts, ListSortDirection.Ascending);

// Fill these in from the puzzle description once known.
long? expectedPart1Sample = 186276;
long? expectedPart2Sample = 193050;

var sample = Parse(Helper.ReadInputLines("sample.txt"));
var input = Parse(Helper.ReadInputLines("input.txt"));

Run("Part 1", Part1, sample, input, expectedPart1Sample);
Run("Part 2", Part2, sample, input, expectedPart2Sample);

void Run<T>(string name, Func<T, long> part, T sample, T input, long? expectedSample)
{
    long sampleResult = part(sample);
    if (expectedSample is { } expected && sampleResult != expected)
    {
        Console.WriteLine($"{name} sample: expected {expected}, got {sampleResult}");
    }
    else
    {
        Console.WriteLine($"{name} sample: {sampleResult}");
    }

    var stopwatch = Stopwatch.StartNew();
    long result = part(input);
    Console.WriteLine($"{name}: {result} ({stopwatch.Elapsed.TotalMilliseconds:F1} ms)");
}
