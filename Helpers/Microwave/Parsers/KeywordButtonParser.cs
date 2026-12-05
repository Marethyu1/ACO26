namespace Helpers.Microwave.Parsers;

public class KeywordButtonParser(string keyword, Func<IButton> create) : IButtonParser
{
    public bool TryParse(string token, out IButton? button)
    {
        button = token == keyword ? create() : null;
        return button is not null;
    }
}
