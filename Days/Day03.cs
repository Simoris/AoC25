using AoC25.Utils;
using System.Linq;
using Xunit;
using Xunit.Abstractions;

namespace AoC25.Days;

public class Day03(ITestOutputHelper testOutputHelper)
{
    private static int[][] GetInput()
        => InputHelper.ReadInput("03")
            .Select(x => x.ToCharArray().Select(c => int.Parse(c.ToString())).ToArray())
            .ToArray();
    private static long MaxJoltage(int[] batteries, int digitsToTake)
    {
        var firstDigit = batteries.Take(batteries.Length - digitsToTake + 1).Max();
        if (digitsToTake == 1)
            return firstDigit;

        var firstIndex = Array.IndexOf(batteries, firstDigit);
        return ((long)Math.Pow(10, digitsToTake - 1))*firstDigit + MaxJoltage(batteries.Skip(firstIndex + 1).ToArray(), digitsToTake - 1);
    }

    [Fact]
    public void Part1()
    {
        var batteries = GetInput();
        var result = batteries.Select(x => MaxJoltage(x, 2)).Sum();
        testOutputHelper.WriteLine(result);
    }

    [Fact]
    public void Part2()
    {
        var batteries = GetInput();
        var result = batteries.Select(x => MaxJoltage(x, 12)).Sum();
        testOutputHelper.WriteLine(result);
    }
}
