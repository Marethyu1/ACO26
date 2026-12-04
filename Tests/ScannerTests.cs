using Helpers;
using Solutions;

namespace Tests;

public class ScannerTests
{
    [Theory]
    [InlineData("r", 1)]
    [InlineData("rr", 1)]
    [InlineData("roro", 2)]
    [InlineData("rgbrgbrgbr", 3)]
    public void CanDetectHasRepeatingSubstring(string barcode, int expectedSize)
    {
        var instructions = barcode.Select(InstructionParser.Parse)
            .ToArray();
        var repeating = Scanner.HasRepeatingSubstring(instructions, out var size);
        
        Assert.True(repeating);
        Assert.Equal(expectedSize, size);
        
    }
}