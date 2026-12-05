namespace Helpers.Microwave;

public class BasicButton(int buttonNumber) : IButton
{
    public override string ToString()
    {
        return $"[{buttonNumber}]";
    }
    
    public long Press(long input)
    {
        return long.Parse($"{input}{buttonNumber}");
    }
}