namespace Helpers.Microwave;

public class BackSpaceButton: IButton
{
    public long Apply(long input)
    {
        var inputAsString = input.ToString();
        if (inputAsString.Length == 1)
        {
            return 0;
        }
        return long.Parse(inputAsString.TrimEnd(inputAsString.Last()));
    }
}