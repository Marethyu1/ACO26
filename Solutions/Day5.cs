using Helpers.Microwave;

namespace Solutions;

public class Day5(IEnumerable<IButton> buttons) : ISolution
{
    public long SolvePart1()
    {
        foreach (var button in buttons)
        {
            Console.WriteLine(button);
        }
        return -1;
    }

    public long SolvePart2()
    {
        return -1;
    }

    public static ISolution Load(string filePath)
    {
        var buttons = File.ReadAllText(filePath)
            .Split(" ")
            .Select(ButtonFactory.Create);
        return new Day5(buttons);
    }
}