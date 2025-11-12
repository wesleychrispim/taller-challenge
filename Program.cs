using System.Text.Json;
using TestSummaryApp.Models;

var results = new List<TestResult>();

string? line;
while ((line = Console.ReadLine()) != null)
{
    if (string.IsNullOrWhiteSpace(line)) continue;
    try
    {
        var test = JsonSerializer.Deserialize<TestResult>(line);
        if (test != null) results.Add(test);
    }
    catch
    {
    }
}

if (results.Count == 0)
{
    Console.WriteLine("No valid test data found.");
    return;
}

int totalTests = results.Select(r => r.TestName).Distinct().Count();
int totalRuns = results.Select(r => r.RunId).Distinct().Count();
int passed = results.Count(r => r.Status == "Passed");
int failed = results.Count(r => r.Status == "Failed");
int skipped = results.Count(r => r.Status == "Skipped");
double passRate = (passed + failed + skipped) == 0 ? 0 : (double)passed / (passed + failed + skipped) * 100;
double totalDuration = results.Where(r => r.DurationMs.HasValue).Sum(r => r.DurationMs.Value);

Console.WriteLine("=== Summary ===");
Console.WriteLine($"Tests: {totalTests}");
Console.WriteLine($"Runs: {totalRuns}");
Console.WriteLine($"Pass Rate: {passRate:F2}%");
Console.WriteLine($"Total Duration (ms): {totalDuration}");
Console.WriteLine();

var flakyTests = results
    .GroupBy(r => r.TestName)
    .Where(g => g.Select(r => r.Status).Distinct().Count() > 1)
    .Select(g => g.Key)
    .OrderBy(x => x)
    .ToList();

Console.WriteLine("=== Flaky Tests ===");
if (flakyTests.Any())
{
    foreach (var t in flakyTests)
        Console.WriteLine(t);
}
else
{
    Console.WriteLine("None");
}
Console.WriteLine();

int shardCount = args.Length > 0 && int.TryParse(args[0], out var s) ? s : 2;

var avgDurations = results
    .Where(r => r.DurationMs.HasValue)
    .GroupBy(r => r.TestName)
    .Select(g => new
    {
        TestName = g.Key,
        AvgDuration = g.Average(r => r.DurationMs.Value)
    })
    .OrderByDescending(x => x.AvgDuration)
    .ToList();

var shards = Enumerable.Range(0, shardCount)
    .Select(_ => new List<string>())
    .ToList();

var shardTimes = new double[shardCount];

foreach (var test in avgDurations)
{
    int target = Array.IndexOf(shardTimes, shardTimes.Min());
    shards[target].Add(test.TestName!);
    shardTimes[target] += test.AvgDuration;
}

Console.WriteLine("=== Shards ===");
for (int i = 0; i < shardCount; i++)
{
    Console.WriteLine($"Shard {i + 1} (total {shardTimes[i]:F0} ms):");
    foreach (var t in shards[i])
        Console.WriteLine($"  - {t}");
}
