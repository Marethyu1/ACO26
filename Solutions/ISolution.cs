namespace Solutions;

public interface ISolution
{
    long SolvePart1();
    
    long SolvePart2();
    
    static abstract ISolution Load(string filePath);
}