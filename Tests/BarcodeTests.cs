using Helpers;

namespace Tests;

public class BarcodeTests
{
    
    [Theory]
    [InlineData("rgbrgbrgbr", 3)]
    [InlineData("bvbg?v??", 4)]
    [InlineData("rvr", 2)]
    [InlineData("???", 1)]
    public void PatternLength(string barcode, int expectedPatternLength)
    {
        Assert.Equal(expectedPatternLength, barcode.ToInstruction().BarcodeLength());
    }
    
}