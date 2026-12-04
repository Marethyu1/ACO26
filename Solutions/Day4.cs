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
        return _barcodes.Aggregate(0, (accumulator, barcode) =>
        {
            // Console.WriteLine(barcode.AsString());
            var len = barcode.FindPrintableLength();
            // Console.WriteLine("\t" + len);
            return accumulator + len;
        });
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
        return _barcodes.SelectMany(x => x).ToArray().FindPrintableLength();
    }

    public static ISolution Load(string filePath)
    {
        var barcodes = File.ReadAllLines(filePath)
            .Select(x => x.Select(InstructionParser.Parse).ToArray()).ToArray();

        return new Day4(barcodes);
    }
}