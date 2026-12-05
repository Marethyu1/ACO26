using Helpers.Microwave;

namespace Tests;

public class MicrowaveTests
{
    [Fact]
    public void CanApplyBasicButton()
    {
        var button = new BasicButton(5);
        var result = button.Apply(12);
        Assert.Equal(125, result);
    }
    
    [Fact]
    public void CanApplyMultButton()
    {
        var button = new MultButton(11);
        var result = button.Apply(123);
        Assert.Equal(1353, result);
    }
    
    [Fact]
    public void CanApplyDivideButton()
    {
        var button = new DivideButton(7);
        var result = button.Apply(118);
        Assert.Equal(16, result);
        Assert.Equal(2, button.Apply(result));
    }

    [Fact]
    public void CanApplyOctalButton()
    {
        var button = new OctalButton();
        var result = button.Apply(123);
        Assert.Equal(173, result);
        Assert.Equal(255, button.Apply(result));
    }

    [Fact]
    public void CanApplyBackSpaceButton()
    {
        var button = new BackSpaceButton();
        var result = button.Apply(123);
        Assert.Equal(12, result);
    }
    
    [Fact]
    public void CanApplyReplaceButton()
    {
        var button = new ReplaceButton(1, 9);
        var result = button.Apply(123);
        Assert.Equal(923, result);
    }

    [Theory]
    [InlineData("[9]", typeof(BasicButton))]
    [InlineData("[*9]", typeof(MultButton))]
    [InlineData("[/2]", typeof(DivideButton))]
    [InlineData("[1->9]", typeof(ReplaceButton))]
    [InlineData("[oct]", typeof(OctalButton))]
    [InlineData("[bksp]", typeof(BackSpaceButton))]
    public void FactoryCreatesCorrectButton(string input, Type expected)
    {
        Assert.IsType(expected, ButtonFactory.Create(input));
    }

    [Fact]
    public void FactoryRejectsUnknownButton()
    {
        Assert.Throws<FormatException>(() => ButtonFactory.Create("[nope]"));
    }
}