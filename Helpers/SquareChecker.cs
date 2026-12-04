namespace Helpers;

public static class SquareChecker
{
    public static ((int x, int y) topLeft, (int x, int y) topRight, (int x, int y) bottomLeft, (int x, int y) bottomRight) SquareCoords((int x, int y) topLeft, (int x, int y) bottomRight)
    {
        var dx = bottomRight.x - topLeft.x;
        var dy = bottomRight.y - topLeft.y;

        
        if ((dx + dy) % 2 != 0)
        {
            throw new ArgumentException($"No integer square has {topLeft} and {bottomRight} as opposite corners");
        }
        
        var sumX = topLeft.x + bottomRight.x;
        var sumY = topLeft.y + bottomRight.y;

        var topRight = ((sumX - dy) / 2, (sumY + dx) / 2);
        var bottomLeft = ((sumX + dy) / 2, (sumY - dx) / 2);

        return (topLeft, topRight, bottomLeft, bottomRight);
    }
}