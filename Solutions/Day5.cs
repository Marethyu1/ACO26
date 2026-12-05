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

        var numbers = new HashSet<long>();
        
        foreach (var permutation in Helpers.Permutations.GetPermutations(buttons, 3))
        {
           var result = permutation.Aggregate((long) 0, (acc, button) => button.Press(acc));
           numbers.Add(result);
        }
        return numbers.Aggregate((long) 0, (acc, number) => acc + number);
        
    }

    public long SolvePart2()
    {
        var visited = new HashSet<long>();
        var queue = new Queue<long>();
        
        queue.Enqueue(0);
        
        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            if (!visited.Add(current))
            {
                continue;
            }

            foreach (var button in buttons)
            {
                var result = button.Press(current);
                if (result >= 10000) continue;
                if (!visited.Contains(result))
                {
                    queue.Enqueue(result);
                }
            }
        }
        
        return visited.Aggregate((long) 0, (acc, number) => acc + number);
    }

    public static ISolution Load(string filePath)
    {
        var buttons = File.ReadAllText(filePath)
            .Split(" ")
            .Select(ButtonFactory.Create);
        return new Day5(buttons);
    }
}