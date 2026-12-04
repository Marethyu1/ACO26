namespace Helpers;

public static class BarcodeExtensions
{

    public static int BarcodeLength(this Instruction[] instructions)
    {
        for (var i=1; i < instructions.Length; i++)
        {
            if (instructions.IsRepeatingPattern(i))
            {
                return i;
            }
        }
        
        return -1;
    }
    
    private static bool IsRepeatingPattern(this Instruction[] instructions, int patternSize)
    {
        var pattern = instructions[..patternSize];
        for (var i = 0; i < instructions.Length; i++)
        {
            if (instructions[i] != Instruction.Unknown && instructions[i] != pattern[i % patternSize])
            {
                return false;
            }
        }
        
        return true;
    }
    
    
    
}