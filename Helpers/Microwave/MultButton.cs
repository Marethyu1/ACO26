namespace Helpers.Microwave;

public class MultButton(int buttonNumber): IButton
{
    public long Apply(long input)
    {
        return input * buttonNumber;
    }
}