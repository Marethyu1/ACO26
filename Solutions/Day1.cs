namespace Solutions;

public class Day1(int[] lines) : ISolution<Day1>
{
    
    public long SolvePart1()
    {
        return lines.GroupBy(x => x)
            .ToDictionary(x => x.Key, x => x.Count())
            .OrderByDescending(x => x.Value)
            .Take(3)
            .Aggregate(1, (acc, x) => acc * x.Key);
    }

    public long SolvePart2()
    {
        return lines.GroupBy(x => x)
            .ToDictionary(x => x.Key, x => x.Count())
            .OrderByDescending(x => x.Value)
            .Reverse()
            .Take(3)
            .Aggregate(1, (acc, x) => acc * x.Key);
    }

    public static Day1 Load(string filePath)
    {
        var lines = File.ReadAllLines(filePath).Select(int.Parse).ToArray();
        return new Day1(lines);
    }
}