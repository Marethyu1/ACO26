
namespace Helpers;

public static class BarcodeExtensions
{
    
    public static int BarcodeLength(this Instruction[] instructions)
    {
        if (instructions[0] == Instruction.Unknown) return -1;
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
    
    public static string AsString(this Instruction[] instructions)
    {
        return string.Concat(instructions.Select(i => i == Instruction.Unknown ? "?" : i.ToString()));
    }
    
    public static bool HasUnknownInstruction(this Instruction[] instructions) => instructions.Any(i => i == Instruction.Unknown);

    private static Instruction[] _possibleInstructions = [Instruction.R, Instruction.O, Instruction.Y, Instruction.G, Instruction.B, Instruction.V
    ];    
    
    public static int FindPrintableLength(this Instruction[] barcode)
    {

        for (var chunkSize = 1; chunkSize < barcode.Length; chunkSize++)
        {
            var transposedInstructions = new List<Instruction[]>();
            for (var i=0; i < barcode.Length;  i+= chunkSize)
            {
                transposedInstructions.Add([.. barcode.Skip(i).Take(chunkSize)]);
            }

            var isValid = true;
            
            for (var i = 0; i < transposedInstructions[0].Length; i++)
            {
                var column = transposedInstructions
                    .Where(x => x.Length > i)
                    .Select(instruction => instruction[i])
                    .ToList();
                if (column.Where(x => x != Instruction.Unknown).Distinct().Count() > 1)
                {
                    isValid = false;
                }
            }

            if (isValid)
            {
                return chunkSize;
            }
        }

        return -1;
    }
    
    
    
}