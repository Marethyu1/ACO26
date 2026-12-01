namespace Solutions;

public interface ISolution<out T>
{
    long SolvePart1();
    
    long SolvePart2();
    
    static abstract T Load(string filePath);
}