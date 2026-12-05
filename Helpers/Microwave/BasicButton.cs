namespace Helpers.Microwave;

public class BasicButton(int buttonNumber) : IButton
{
    public long Apply(long input)
    {
        return long.Parse($"{input}{buttonNumber}");
    }
}