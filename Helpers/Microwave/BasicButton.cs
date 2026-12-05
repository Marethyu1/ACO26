namespace Helpers.Microwave;

public class BasicButton(int buttonNumber) : IButton
{
    public override string ToString()
    {
        return $"[{buttonNumber}]";
    }
    
    public long Apply(long input)
    {
        return long.Parse($"{input}{buttonNumber}");
    }
}