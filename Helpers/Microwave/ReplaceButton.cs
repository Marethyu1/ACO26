namespace Helpers.Microwave;

public class ReplaceButton(int from, int to): IButton
{
    public long Apply(long input)
    {
        return long.Parse(input.ToString().Replace(from.ToString(), to.ToString()));
    }
}