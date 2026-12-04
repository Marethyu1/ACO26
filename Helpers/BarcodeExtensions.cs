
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
        
        var stack = new Queue<Instruction[]>();
        stack.Enqueue([..barcode]);
        var visited = new HashSet<string>();
        var printableLength = barcode.Length;

        while (stack.Count > 0)
        {
            var currentBarcode = stack.Dequeue();
            if (currentBarcode.BarcodeLength() > 0)
            {
                printableLength = Math.Min(printableLength, currentBarcode.BarcodeLength());
                if (printableLength == 1)
                {
                    return printableLength;
                }
            }
            var barcodeAsString = currentBarcode.AsString();
            
            if (!visited.Add(barcodeAsString)) continue;
            
            if (!currentBarcode.HasUnknownInstruction()) continue;
            
            var indexOfNextUnknownInstruction = Array.FindIndex(currentBarcode, x => x == Instruction.Unknown);
            foreach (var instruction in _possibleInstructions)
            {
                var newBarcode = (Instruction[])currentBarcode.Clone();
                newBarcode[indexOfNextUnknownInstruction] = instruction;
                stack.Enqueue(newBarcode);
            }
        }

        return printableLength;
    }
    
    
    
}