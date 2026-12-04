using Helpers;

namespace Solutions;


public static class Scanner
{
    public static bool HasRepeatingSubstring(Instruction[] barcode, out int size)
    {
        size = 0;
        if (barcode.Contains(Instruction.Unknown))
        {
            return false;
        }

        if (barcode.Length == 1)
        {
            size = 1;
            return true;
        }
        
        var segmentSize = 1;
        while (segmentSize <= barcode.Length / 2)
        {
            if (HasRepeatingSubstring(barcode, segmentSize))
            {
                size = segmentSize;
                return true;
            }
            segmentSize++;
        }
        return false;
    }
    
    private static bool HasRepeatingSubstring(Instruction[] barcode, int segmentSize)
    {
        var barcodeString = string.Join("", barcode.Select(x => x.ToString()));
        var pattern = barcodeString[..segmentSize];
        
        for (int i = segmentSize; i < barcode.Length / segmentSize; i+= segmentSize)
        {
            var substring = barcodeString.Substring(i, segmentSize);
            if (substring != pattern)
            {
                return false;
            }
        }
        return true;
    }
}

public class Day4: ISolution
{
    private readonly Instruction[][] _barcodes;

    public Day4(Instruction[][] instructions)
    {
        _barcodes = instructions;
    }

    public long SolvePart1()
    {
        Print();
        var instructions = Enum.GetValuesAsUnderlyingType<Instruction>();
        var validInstructions = instructions.Cast<Instruction>().ToArray()
            .Where(x => x != Instruction.Unknown)
            .ToArray();

        long count = 0;
        
        foreach (var barcode in _barcodes)
        {
            var slots = barcode.Count(x => x == Instruction.Unknown);
            var minSize = barcode.Length;
            
            foreach (var instruction in validInstructions.GetCombinations(slots))
            {
                var instructionArray = instruction.ToArray();
                var i = 0;
                var barcodeCopy = (Instruction[])barcode.Clone();
                for (var j = 0; j < barcode.Length; j++)
                {
                    if (barcodeCopy[j] == Instruction.Unknown)
                    {
                        barcodeCopy[j] = instructionArray[i];
                        i++;
                    }
                }
                
                
                if (Scanner.HasRepeatingSubstring(barcodeCopy, out var size))
                {
                    minSize = Math.Min(minSize, size);
                }
            }
            
            count += minSize;
            
            Console.WriteLine(minSize + " " + string.Join("", barcode.Select(x => x == Instruction.Unknown ? "?" : x.ToString())));
        }
        
        return count;
    }

    private void Print()
    {
        foreach (var barcode in _barcodes)
        {
            Console.WriteLine(string.Join("", barcode.Select(x => x == Instruction.Unknown ? "?" : x.ToString())));
        }
    }

    public long SolvePart2()
    {
        return 2;
    }

    public static ISolution Load(string filePath)
    {
        var barcodes = File.ReadAllLines(filePath)
            .Select(x => x.Select(InstructionParser.Parse).ToArray()).ToArray();

        return new Day4(barcodes);
    }
}