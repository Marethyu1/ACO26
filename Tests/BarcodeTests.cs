using Helpers;

namespace Tests;

public class BarcodeTests
{
    [Theory]
    [InlineData("rogbyv")]
    public void IsPrintable(string barcode)
    {
        Assert.True(barcode.ToInstruction()
            .IsPrintableBarcode());
    }
    
}