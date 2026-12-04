using Helpers;

namespace Solutions;

public class Tape(IEnumerable<Instruction> instructions)
{
    private readonly List<Instruction> _instructions = [.. instructions];
    
    private int _currentIndex = 0;

    public int Next(Instruction instruction)
    {
        var count = 0;
        while (count == 0 || instruction != _instructions[_currentIndex])
        {
            _currentIndex = (_currentIndex + 1) % _instructions.Count;
            count++;
        }
        return count;
    }
}

public record RobotProgram(IEnumerable<Instruction> Instructions);


public class Day2(RobotProgram robotProgram): ISolution
{

    public long SolvePart1()
    {
        var tape = new Tape(new List<Instruction>()
        {
            Instruction.R,
            Instruction.O,
            Instruction.Y,
            Instruction.G,
            Instruction.B,
            Instruction.V
        });
        
        return robotProgram.Instructions
            .Aggregate(0, (count, instruction) => count + tape.Next(instruction));
}

    public long SolvePart2()
    {
        var tape = new Tape(new List<Instruction>()
        {
            Instruction.R,
            Instruction.O,
            Instruction.Y,
            Instruction.G,
            Instruction.B,
            Instruction.V
        });

        var order = new Dictionary<Instruction, int>
        {
            [Instruction.R] = 0,
            [Instruction.V] = 1,
            [Instruction.B] = 2,
            [Instruction.G] = 3,
            [Instruction.Y] = 4,
            [Instruction.O] = 5
        };

        var sorted = robotProgram.Instructions.OrderBy(i => order[i]).ToList();
        
        return sorted
            .Aggregate(0, (count, instruction) => count + tape.Next(instruction));
    }

    public static ISolution Load(string filePath)
    {
        var instructions = File.ReadAllText(filePath)
            .Select(InstructionParser.Parse);
        return new Day2(new RobotProgram(instructions));
    }
}