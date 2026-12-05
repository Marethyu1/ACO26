namespace Helpers.Microwave;

public class ReplaceButton(int from, int to): IButton
{
    public override string ToString()
    {
        return $"[{from}->{to}]";
    }
    
    public long Press(long input)
    {
        return long.Parse(input.ToString().Replace(from.ToString(), to.ToString()));
    }
}