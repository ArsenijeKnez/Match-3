using System.Collections.Generic;
using UnityEngine;

public class MatchChecker
{
    private int width;
    private int height;

    public MatchChecker(int width, int height)
    {
        this.width = width;
        this.height = height;
    }

    public List<Gem> GetAllMatches(Gem[,] grid)
    {
        List<Gem> matches = new List<Gem>();

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width - 2; x++)
            {
                Gem g1 = grid[x, y];
                Gem g2 = grid[x + 1, y];
                Gem g3 = grid[x + 2, y];

                if (g1 != null && g2 != null && g3 != null &&
                    g1.type == g2.type && g2.type == g3.type)
                {
                    if (!matches.Contains(g1)) matches.Add(g1);
                    if (!matches.Contains(g2)) matches.Add(g2);
                    if (!matches.Contains(g3)) matches.Add(g3);
                }
            }
        }

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height - 2; y++)
            {
                Gem g1 = grid[x, y];
                Gem g2 = grid[x, y + 1];
                Gem g3 = grid[x, y + 2];

                if (g1 != null && g2 != null && g3 != null &&
                    g1.type == g2.type && g2.type == g3.type)
                {
                    if (!matches.Contains(g1)) matches.Add(g1);
                    if (!matches.Contains(g2)) matches.Add(g2);
                    if (!matches.Contains(g3)) matches.Add(g3);
                }
            }
        }

        return matches;
    }

    public bool IsPartOfMatch(Gem[,] grid, int x, int y)
    {
        if (grid[x, y] == null) return false;
        GemType type = grid[x, y].type;

        int countH = 1;
        int i = x - 1;
        while (i >= 0 && grid[i, y] != null && grid[i, y].type == type) { countH++; i--; }
        i = x + 1;
        while (i < width && grid[i, y] != null && grid[i, y].type == type) { countH++; i++; }
        if (countH >= 3) return true;

        int countV = 1;
        i = y - 1;
        while (i >= 0 && grid[x, i] != null && grid[x, i].type == type) { countV++; i--; }
        i = y + 1;
        while (i < height && grid[x, i] != null && grid[x, i].type == type) { countV++; i++; }

        return countV >= 3;
    }

    public void SwapTypes(Gem a, Gem b)
    {
        var temp = a.type;
        a.type = b.type;
        b.type = temp;
    }

    public bool HasMatchAfterSwap(Gem[,] grid, int x1, int y1, int x2, int y2)
    {
        Gem a = grid[x1, y1];
        Gem b = grid[x2, y2];

        if (a == null || b == null) return false;

        SwapTypes(a, b);
        bool result = IsPartOfMatch(grid, x1, y1) || IsPartOfMatch(grid, x2, y2);
        SwapTypes(a, b);
        return result;
    }

    public int CountAvailableMoves(Gem[,] grid)
    {
        int count = 0;

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Gem current = grid[x, y];
                if (current == null) continue;

                if (x < width - 1 && HasMatchAfterSwap(grid, x, y, x + 1, y)) count++;
                if (y < height - 1 && HasMatchAfterSwap(grid, x, y, x, y + 1)) count++;
            }
        }

        return count;
    }
}
