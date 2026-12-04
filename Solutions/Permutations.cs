namespace Solutions;

//RRR
//RRO
//RRY
//RRG
//RRB
//RRV

public static class Permutations
{
    public static IEnumerable<IEnumerable<T>> GetCombinations<T>(this IEnumerable<T> elements, int k)
    {
        var list = elements.ToList();
        if (k < 0)
            yield break;

        foreach (var combination in GetCombinationsRecursive(list, k))
        {
            yield return combination;
        }
    }

    private static IEnumerable<IEnumerable<T>> GetCombinationsRecursive<T>(List<T> list, int k)
    {
        if (k == 0)
        {
            yield return Enumerable.Empty<T>();
            yield break;
        }

        for (int i = 0; i < list.Count; i++)
        {
            var currentElement = list[i];
            foreach (var subCombination in GetCombinationsRecursive(list, k - 1))
            {
                yield return new[] { currentElement }.Concat(subCombination);
            }
        }
    }
}