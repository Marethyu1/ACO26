namespace Helpers.Microwave;

public class OctalButton: IButton
{
    public override string ToString()
    {
        return "[oct]";
    }

    public long Press(long input)
    {
        return Convert.ToInt64(Convert.ToString(input, 8));
    }
}