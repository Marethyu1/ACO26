using Helpers;

namespace Tests;

public class BarcodeTests
{
    
    [Theory]
    [InlineData("rgbrgbrgbr", 3)]
    [InlineData("bvbg?v??", 4)]
    [InlineData("rvr", 2)]
    [InlineData("???", -1)]
    [InlineData("b???b?", 1)]
    [InlineData("?rv", -1)]
    public void PatternLength(string barcode, int expectedPatternLength)
    {
        Assert.Equal(expectedPatternLength, barcode.ToInstruction().BarcodeLength());
    }
    
    [Theory]
    [InlineData("rgbrgbrgbr", 3)]
    [InlineData("?rv", 2)]
    [InlineData("o??v???y", 5)]
    [InlineData("??bg?v??", 4)]
    [InlineData("??b?????", 1)]
    [InlineData("???", 1)]
    [InlineData("rro???g?g?????r???????g???yy?v?o???vb?g???y??v?or????r?o????????r??v?r", 16)]
    public void Solves(string barcode, int expectedLength)
    {
        var barcodeInstructions = barcode.ToInstruction();
        var length = barcodeInstructions.FindPrintableLength();
        
        Assert.Equal(expectedLength, length);
    }
    
}