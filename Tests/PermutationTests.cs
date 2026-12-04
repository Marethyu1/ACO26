using Helpers;
using Solutions;

namespace Tests;

public class PermutationTests
{
    [Fact]
    public void DeterminesPermutation()
    {
        var list1 = new List<int>() { 1, 2, 3 };
        
        var instructions = "rogbyv".Select(InstructionParser.Parse)
            .ToArray();
        
        var perms = instructions.GetCombinations(3)
            .ToList();
        var array = "rog".Select(InstructionParser.Parse).ToArray();
        
        Assert.Contains(array, perms);
        Assert.Contains("rrr".Select(InstructionParser.Parse).ToArray(), perms);


    }
}