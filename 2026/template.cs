#:project ../Helpers.csproj

using System.Diagnostics;

// Change the return type to whatever shape the puzzle needs.
string[] Parse(string[] lines) => lines;

long Part1(string[] input) => 0;

long Part2(string[] input) => 0;

// Fill these in from the puzzle description once known.
long? expectedPart1Sample = null;
long? expectedPart2Sample = null;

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
