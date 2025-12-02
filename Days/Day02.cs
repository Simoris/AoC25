using AoC25.Utils;
using Xunit;
using Xunit.Abstractions;

namespace AoC25.Days;

public class Day02(ITestOutputHelper testOutputHelper)
{
    private readonly ITestOutputHelper _testOutputHelper = testOutputHelper;

    private static bool IsInvalidId(long id)
    {
        string idStr = id.ToString();
        
        // Must have even length to be made of a repeated sequence
        if (idStr.Length % 2 != 0)
            return false;
        
        // Split in half and check if both halves are equal
        int halfLength = idStr.Length / 2;
        string firstHalf = idStr.Substring(0, halfLength);
        string secondHalf = idStr.Substring(halfLength);
        
        return firstHalf == secondHalf;
    }

    private static bool IsInvalidIdPart2(long id)
    {
        string idStr = id.ToString();
        int length = idStr.Length;
        
        // Try all possible sequence lengths that could repeat at least twice
        // Sequence length d must divide the total length, and we need at least 2 repetitions
        for (int d = 1; d <= length / 2; d++)
        {
            if (length % d != 0)
                continue; // d must divide length evenly
            
            int repetitions = length / d;
            if (repetitions < 2)
                continue; // Need at least 2 repetitions
            
            // Check if all parts are equal
            string firstPart = idStr.Substring(0, d);
            bool allEqual = true;
            
            for (int i = 1; i < repetitions; i++)
            {
                string part = idStr.Substring(i * d, d);
                if (part != firstPart)
                {
                    allEqual = false;
                    break;
                }
            }
            
            if (allEqual)
                return true;
        }
        
        return false;
    }

    private static List<(long Start, long End)> MergeRanges(List<(long Start, long End)> ranges)
    {
        if (ranges.Count == 0)
            return ranges;
        
        // Sort by start value
        var sorted = ranges.OrderBy(r => r.Start).ToList();
        var merged = new List<(long Start, long End)>();
        
        long currentStart = sorted[0].Start;
        long currentEnd = sorted[0].End;
        
        for (int i = 1; i < sorted.Count; i++)
        {
            // If ranges overlap or are adjacent (end + 1 >= start), merge them
            if (sorted[i].Start <= currentEnd + 1)
            {
                // Merge: extend current range
                currentEnd = Math.Max(currentEnd, sorted[i].End);
            }
            else
            {
                // No overlap: save current range and start new one
                merged.Add((currentStart, currentEnd));
                currentStart = sorted[i].Start;
                currentEnd = sorted[i].End;
            }
        }
        
        // Add the last range
        merged.Add((currentStart, currentEnd));
        
        return merged;
    }

    private static long SumInvalidIds(string[] lines, Func<long, bool> isValidInvalid)
    {
        // Input is a single line with comma-separated ranges
        string input = lines[0];
        string[] rangeStrings = input.Split(',', StringSplitOptions.RemoveEmptyEntries);
        
        // Parse all ranges
        var ranges = new List<(long Start, long End)>();
        foreach (string rangeStr in rangeStrings)
        {
            string[] parts = rangeStr.Split('-');
            long start = long.Parse(parts[0]);
            long end = long.Parse(parts[1]);
            ranges.Add((start, end));
        }
        
        // Merge overlapping ranges to avoid checking the same IDs multiple times
        var mergedRanges = MergeRanges(ranges);
        
        // Use HashSet to cache invalid IDs we've already found (in case of any remaining overlaps)
        var foundInvalidIds = new HashSet<long>();
        long sum = 0;
        
        // Check each merged range
        foreach (var (start, end) in mergedRanges)
        {
            for (long id = start; id <= end; id++)
            {
                // Only check and add if we haven't seen this ID before
                if (!foundInvalidIds.Contains(id) && isValidInvalid(id))
                {
                    foundInvalidIds.Add(id);
                    sum += id;
                }
            }
        }
        
        return sum;
    }

    [Fact]
    public void Part1()
    {
        string[] lines = InputHelper.ReadInput("02");
        long sum = SumInvalidIds(lines, IsInvalidId);
        _testOutputHelper.WriteLine(sum.ToString());
    }

    [Fact]
    public void Part2()
    {
        string[] lines = InputHelper.ReadInput("02");
        long sum = SumInvalidIds(lines, IsInvalidIdPart2);
        _testOutputHelper.WriteLine(sum.ToString());
    }
}
