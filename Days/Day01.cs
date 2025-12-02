using AoC25.Utils;
using Xunit;
using Xunit.Abstractions;

namespace AoC25.Days;

public class Day01(ITestOutputHelper testOutputHelper)
{
    private readonly ITestOutputHelper _testOutputHelper = testOutputHelper;

    private static (int[] Left, int[] Right) LoadData(){
        string[] lines = InputHelper.ReadInput("01");

        var left = lines.Select(x => int.Parse(x.Split(' ', StringSplitOptions.RemoveEmptyEntries)[0])).ToArray();
        var right =lines.Select(x => int.Parse(x.Split(' ', StringSplitOptions.RemoveEmptyEntries)[1])).ToArray();
        return (left, right);
    }

    [Fact]
    public void Part1()
    {
        string[] lines = InputHelper.ReadInput("01");
        
        int dialPosition = 50; // Start at 50
        int countAtZero = 0;
        
        foreach (string line in lines)
        {
            char direction = line[0];
            int distance = int.Parse(line[1..]);
            
            // Apply rotation
            if (direction == 'L')
            {
                // Left: subtract (toward lower numbers)
                dialPosition = (dialPosition - distance + 100) % 100;
            }
            else // direction == 'R'
            {
                // Right: add (toward higher numbers)
                dialPosition = (dialPosition + distance) % 100;
            }
            
            // Count if dial is at 0 after this rotation
            if (dialPosition == 0)
            {
                countAtZero++;
            }
        }
        
        _testOutputHelper.WriteLine(countAtZero.ToString());
    }

    [Fact]
    public void Part2()
    {
        string[] lines = InputHelper.ReadInput("01");
        
        int dialPosition = 50; // Start at 50
        int countAtZero = 0;
        
        foreach (string line in lines)
        {
            char direction = line[0];
            int distance = int.Parse(line[1..]);
            int startPosition = dialPosition;
            
            // Count how many times the dial points at 0 during the rotation
            // Count positions after clicks (k=1 through k=distance) where dial is at 0
            
            if (direction == 'L')
            {
                // Left: subtract (toward lower numbers)
                for (int k = 1; k <= distance; k++)
                {
                    int position = ((startPosition - k) % 100 + 100) % 100;
                    if (position == 0)
                    {
                        countAtZero++;
                    }
                }
                
                dialPosition = ((dialPosition - distance) % 100 + 100) % 100;
            }
            else // direction == 'R'
            {
                // Right: add (toward higher numbers)
                for (int k = 1; k <= distance; k++)
                {
                    int position = (startPosition + k) % 100;
                    if (position == 0)
                    {
                        countAtZero++;
                    }
                }
                
                dialPosition = (dialPosition + distance) % 100;
            }
        }
        
        _testOutputHelper.WriteLine(countAtZero.ToString());
    }
}