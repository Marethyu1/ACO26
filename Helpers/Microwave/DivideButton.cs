namespace Helpers.Microwave;

public class DivideButton(int buttonNumber): IButton
{
    public override string ToString()
    {
        return $"[/{buttonNumber}]";
    }
    public long Press(long input)
    {
        return input / buttonNumber;
    }
}