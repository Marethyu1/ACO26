namespace Helpers.Microwave;

public class DivideButton(int buttonNumber): IButton
{
    public long Apply(long input)
    {
        return input / buttonNumber;
    }
}