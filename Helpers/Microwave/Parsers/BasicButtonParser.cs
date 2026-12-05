namespace Helpers.Microwave.Parsers;

public class BasicButtonParser : IButtonParser
{
    public bool TryParse(string token, out IButton? button)
    {
        button = int.TryParse(token, out var digit) ? new BasicButton(digit) : null;
        return button is not null;
    }
}
