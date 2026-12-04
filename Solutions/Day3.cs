namespace Solutions;

public enum Tile
{ 
    Empty, 
    Tree
}

public class Day3(Tile[][] grid) : ISolution
{
    public long SolvePart1()
    {
        var counter = 0;
        foreach (var row in grid)   
        {
            Console.WriteLine(string.Join("", row.Select(t => t == Tile.Tree ? '#' : '.')));
        }

        for (var i = 0; i < grid.Length; i++)
        {
            for (var j = 0; j < grid[i].Length; j++)
            {
                if (grid[i][j] == Tile.Empty)
                {
                    continue;
                }
                
                var squaresRemaining = grid.Length - i;
                
                for (var x = 1; x < squaresRemaining; x++)
                {
                    var topLeft = (i, j);
                    var topRight = (i, j + x);
                    var bottomLeft = (i + x, j);
                    var bottomRight = (i + x, j + x);
                    
                    if (IsSquare(topLeft, topRight, bottomLeft, bottomRight))
                    {
                        Console.WriteLine($"Found square at {topLeft}, {topRight}, {bottomLeft}, {bottomRight}");
                        counter++;
                    }
                }
            }
        }
        
        return counter;
    }
    
    private bool IsSquare((int x, int y) topLeft, (int x, int y) topRight, (int x, int y) bottomLeft, (int x, int y) bottomRight)
    {
        return InBounds(topLeft.x, topLeft.y) && grid[topLeft.x][topLeft.y] == Tile.Tree &&
               InBounds(topRight.x, topRight.y) && grid[topRight.x][topRight.y] == Tile.Tree &&
               InBounds(bottomLeft.x, bottomLeft.y) && grid[bottomLeft.x][bottomLeft.y] == Tile.Tree &&
               InBounds(bottomRight.x, bottomRight.y) && grid[bottomRight.x][bottomRight.y] == Tile.Tree;
    }
    
    private bool InBounds(int x, int y)
    {
        try
        {
            _ = grid[x][y];
            return true;
        }
        catch (IndexOutOfRangeException)
        {
            return false;
        }
    }

    public long SolvePart2()
    {
        return 1;
    }

    public static ISolution Load(string filePath)
    {
        var lines = File.ReadAllLines(filePath)
            .Select(x => x.Select(ParseTile).ToArray())
            .ToArray();
        return new Day3(lines);
    }
    
    private static Tile ParseTile(char c) => c switch
    {
        '.' => Tile.Empty,
        '#' => Tile.Tree,
        _ => throw new ArgumentException($"Invalid tile character: {c}")
    };
}