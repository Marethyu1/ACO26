
namespace Helpers;

public static class BarcodeExtensions
{
    
    
    public static string AsString(this Instruction[] instructions)
    {
        return string.Concat(instructions.Select(i => i == Instruction.Unknown ? "?" : i.ToString()));
    }
    
    public static int FindPrintableLength(this Instruction[] barcode)
    {

        for (var chunkSize = 1; chunkSize <= barcode.Length; chunkSize++)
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