namespace Helpers.Microwave.Parsers;

/// <summary>Parses tokens of the form "&lt;op&gt;&lt;number&gt;", e.g. "*11" or "/7".</summary>
public class OperatorButtonParser(char op, Func<int, IButton> create) : IButtonParser
{
    public bool TryParse(string token, out IButton? button)
    {
        button = null;
        if (token.Length < 2 || token[0] != op || !int.TryParse(token[1..], out var operand))
        {
            return false;
        }

        button = create(operand);
        return true;
    }
}
