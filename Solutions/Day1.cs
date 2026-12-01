namespace Solutions;

public class Day1(string[] lines) : ISolution<Day1>
{
    private readonly string[] _lines = lines;

    public long SolvePart1()
    {
        return 1;
    }

    public long SolvePart2()
    {
        return 1;
    }

    public static Day1 Load(string filePath)
    {
        var lines = File.ReadAllLines(filePath);
        return new Day1(lines);
    }
}