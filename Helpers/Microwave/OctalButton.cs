namespace Helpers.Microwave;

public class OctalButton: IButton
{
    public override string ToString()
    {
        return "[oct]";
    }

    public long Apply(long input)
    {
        return Convert.ToInt64(Convert.ToString(input, 8));
    }
}