
using Helpers;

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
        var trees = new List<(int x, int y)>();
        foreach (var row in grid)   
        {
            Console.WriteLine(string.Join("", row.Select(t => t == Tile.Tree ? '#' : '.')));
        }
        for (var x = 0; x < grid.Length; x++)
        {
            for (var y = 0; y < grid[x].Length; y++)
            {
                if (grid[x][y] == Tile.Tree)    
                {
                    trees.Add((x, y));
                }
            }
        }
        
        var treeSet = trees.ToHashSet();
        long count = 0;
        

        for (var i = 0; i < trees.Count; i++)
        {
            foreach (var c in GetBottomRightSquareCandidates(i, trees))
            {
                var topLeft = trees[i];
                var bottomRight = c;
                try
                {
                    var (tl, tr, bl, br) = SquareChecker.SquareCoords(topLeft, bottomRight);
                    if (treeSet.Contains(tl) && treeSet.Contains(tr) && treeSet.Contains(bl) && treeSet.Contains(br))
                    {
                        count++;
                    }
                }
                catch (Exception e)
                {
                    continue;
                }
                
            }
        }

        return count;
    }
    
    private static IEnumerable<(int x, int y)> GetBottomRightSquareCandidates(int startIndex, List<(int x, int y)> trees)
    {
        for (var i = startIndex + 1; i < trees.Count; i++)
        {
            if (trees[i].x > trees[startIndex].x && trees[i].y >= trees[startIndex].y)
            {
                yield return trees[i];
            }
        }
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