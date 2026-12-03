namespace AdventOfCode;

public static class Day03
{
  const char TREE = '#';

  public static string Part1(string input)
  {
    List<Cell> grid =
    [
      .. input
        .Split(Environment.NewLine)
        .SelectMany((line, y) => line.ToCharArray().Select((c, x) => new Cell(c == TREE, (x, y)))),
    ];

    decimal maxWidth = grid.Max(g => g.Position.x);
    decimal maxHeight = grid.Max(g => g.Position.y);

    int squareCount = 0;

    for (decimal posY = 0.5M; posY < maxHeight; posY += 0.5M)
    {
      for (decimal posX = 0.5M; posX < maxWidth; posX += 0.5M)
      {
        int positionTreeCount = CountTreeSquares((posX, posY), grid, maxWidth, maxHeight);

        if (positionTreeCount > 0)
        {
          Console.WriteLine($"x: {posX}, y: {posY}, count: {positionTreeCount}");
        }

        squareCount += positionTreeCount;
      }
    }

    return $"{squareCount}";
  }

  private static int CountTreeSquares(
    (decimal x, decimal y) position,
    List<Cell> grid,
    decimal maxWidth,
    decimal maxHeight
  )
  {
    int squareCount = 0;
    decimal currentSize = 0.5M;

    while (true)
    {
      (decimal x, decimal y)[] positions =
      [
        (position.x - currentSize, position.y - currentSize),
        (position.x + currentSize, position.y - currentSize),
        (position.x - currentSize, position.y + currentSize),
        (position.x + currentSize, position.y + currentSize),
      ];

      if (positions.Any(p => p.x < 0 || p.x > maxWidth || p.y < 0 || p.y > maxHeight))
      {
        break;
      }

      if (positions.All(p => grid.Find(c => c.Position == p && c.IsTree) != null))
      {
        squareCount++;
      }

      currentSize += 0.5M;
    }

    return squareCount;
  }

  public static string Part2(string input) => throw new NotImplementedException();

  record Cell(bool IsTree, (decimal x, decimal y) Position);
}
