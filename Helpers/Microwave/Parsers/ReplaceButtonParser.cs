namespace Helpers.Microwave.Parsers;

public class ReplaceButtonParser : IButtonParser
{
    public bool TryParse(string token, out IButton? button)
    {
        button = null;
        var parts = token.Split("->");
        if (parts.Length != 2
            || !int.TryParse(parts[0], out var from)
            || !int.TryParse(parts[1], out var to))
        {
            return false;
        }

        button = new ReplaceButton(from, to);
        return true;
    }
}
