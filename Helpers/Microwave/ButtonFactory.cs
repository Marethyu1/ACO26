using Helpers.Microwave.Parsers;

namespace Helpers.Microwave;

public static class ButtonFactory
{
    private static readonly IButtonParser[] Parsers =
    [
        new KeywordButtonParser("oct", () => new OctalButton()),
        new KeywordButtonParser("bksp", () => new BackSpaceButton()),
        new ReplaceButtonParser(),
        new OperatorButtonParser('/', n => new DivideButton(n)),
        new OperatorButtonParser('*', n => new MultButton(n)),
        new BasicButtonParser(),
    ];

    public static IButton Create(string input)
    {
        var token = input.Trim().TrimStart('[').TrimEnd(']');

        foreach (var parser in Parsers)
        {
            if (parser.TryParse(token, out var button))
            {
                return button!;
            }
        }

        throw new FormatException($"Unrecognised button: '{input}'");
    }
}
