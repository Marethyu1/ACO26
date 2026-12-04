namespace Helpers;

public static class InstructionParser
{
    public static Instruction Parse(char c)
    {
        var instruction = c switch
        {
            'r' => Instruction.R,
            'o' => Instruction.O,
            'y' => Instruction.Y,
            'g' => Instruction.G,
            'b' => Instruction.B,
            'v' => Instruction.V,
            _ => Instruction.Unknown
        };
        return instruction;
    }
    
    public static Instruction[] ToInstruction(this string s)
    {
        return [.. s.Select(Parse)];
    }
}