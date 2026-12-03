namespace Solutions;

public class Day3: ISolution
{
    public long SolvePart1()
    {
        throw new NotImplementedException();
    }

    public long SolvePart2()
    {
        throw new NotImplementedException();
    }

    public static ISolution Load(string filePath)
    {
        var lines = File.ReadAllLines(filePath);
        return new Day3();
    }
}