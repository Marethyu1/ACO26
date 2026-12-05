namespace Helpers.Microwave;

public static class ButtonFactory
{
    private static readonly (Func<string, bool> Match, Func<string, IButton> Create)[] Rules =
    [
        (s => s == "[oct]", _ => new OctalButton()),
        (s => s == "[bksp]", _ => new BackSpaceButton()),
        (s => s.Contains("->"), s =>
        {
            var parts = s.Replace("[", "").Replace("]", "").Split("->");
            return new ReplaceButton(int.Parse(parts[0]), int.Parse(parts[1]));
        }),
        (s => s.Contains("/"), s =>
        {
            var parts = s.Replace("[", "").Replace("]", "").Split("/");
            return new DivideButton(int.Parse(parts[1]));
        }),
        (s => s.Contains("*"), s =>
        {
            var parts = s.Replace("[", "").Replace("]", "").Split("*");
            return new MultButton(int.Parse(parts[1]));
        }),
    ];

    public static IButton Create(string input)
    {
        foreach (var (match, create) in Rules)
        {
            if (match(input)) return create(input);
        }

        return new BasicButton(int.Parse(input.Replace("[", "").Replace("]", "")));
    }
}