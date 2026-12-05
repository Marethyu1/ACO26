namespace Helpers.Microwave;

public class BackSpaceButton: IButton
{
    public override string ToString()
    {
        return "[bksp]";
    }

    public long Press(long input)
    {
        var inputAsString = input.ToString();
        if (inputAsString.Length == 1)
        {
            return 0;
        }
        var trimmed = inputAsString[..^1];
        return long.Parse(trimmed);
    }
}