namespace Helpers.Microwave;

public class OctalButton: IButton
{
    public long Apply(long input)
    {
        return Convert.ToInt64(Convert.ToString(input, 8));
    }
}