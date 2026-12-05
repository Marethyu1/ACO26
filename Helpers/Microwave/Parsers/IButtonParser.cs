namespace Helpers.Microwave.Parsers;

public interface IButtonParser
{
    /// <param name="token">Button text with surrounding brackets already removed, e.g. "1->9".</param>
    bool TryParse(string token, out IButton? button);
}
