using System.Collections.Generic;

public class MatchFinder
{
    public HashSet<Tile> FindMatches(Board board)
    {
        HashSet<Tile> matches = new HashSet<Tile>();
        List<List<Tile>> horizontalRuns = new List<List<Tile>>();
        List<List<Tile>> verticalRuns = new List<List<Tile>>();

        HorizontalSearch(matches, board, horizontalRuns);
        VerticalSearch(matches, board, verticalRuns);

        return matches;
    }
    
    private void HorizontalSearch(HashSet<Tile> matches, Board board, List<List<Tile>> horizontalRuns)
    {
        for (int r = 0; r < board.Rows; r++)
        {
            List<Tile> run = new List<Tile>();

            for (int c = 0; c < board.Cols; c++)
            {
                Search(run, board, matches, horizontalRuns, r, c); 
            }

            FlushRun(matches, run, horizontalRuns); 
        }
    }

    private void VerticalSearch(HashSet<Tile> matches, Board board, List<List<Tile>> verticalRuns)
    {
        for (int c = 0; c < board.Cols; c++)
        {
            List<Tile> run = new List<Tile>();

            for (int r = 0; r < board.Rows; r++)
            {
                Search(run, board, matches, verticalRuns, r, c); 
            }

            FlushRun(matches, run, verticalRuns); 
        }
    }

    private void Search(List<Tile> run, Board board, HashSet<Tile> matches, List<List<Tile>> runs, int r, int c)
    {
        Tile tile = board.GetTile(r, c);

        if (tile == null)
        {
            FlushRun(matches, run, runs); // ← runs eklendi
        }
        else if (run.Count == 0 || run[0].Type == tile.Type)
        {
            run.Add(tile);
        }
        else
        {
            FlushRun(matches, run, runs); // ← runs eklendi
            run.Add(tile);
        }
    }

    private void FlushRun(HashSet<Tile> matches, List<Tile> run, List<List<Tile>> runs)
    {
        if (run.Count >= 3)
        {
            matches.UnionWith(run);
            runs?.Add(new List<Tile>(run)); // ← KOPYA! Yoksa alttaki run.Clear() onu da boşaltır!
        }

        run.Clear();
    }

    public List<BoosterSpawn> FindBoosterSpawns(Board board)
    {
        HashSet<Tile> matches = new HashSet<Tile>();
        List<List<Tile>> horizontalRuns = new List<List<Tile>>();
        List<List<Tile>> verticalRuns = new List<List<Tile>>();

        HorizontalSearch(matches, board, horizontalRuns);
        VerticalSearch(matches, board, verticalRuns);

        List<BoosterSpawn> spawns = new List<BoosterSpawn>();
        HashSet<List<Tile>> usedRuns = new HashSet<List<Tile>>();
        
        // L / T kesişimleri -> Bomb
        foreach (var hRun in horizontalRuns)
        {
            foreach (var vRun in verticalRuns)
            {
                foreach (var tile in hRun)
                {
                    if (vRun.Contains(tile))
                    {
                        spawns.Add(new BoosterSpawn(tile.Row, tile.Col, BoosterType.Bomb, tile.Type));
                        usedRuns.Add(hRun);
                        usedRuns.Add(vRun);
                        break;
                    }
                }
            }
        }
        
        // 2. Kalan yatay seriler (5+ -> ColorBomb, 4 -> RocketHorizontal)
        foreach (var hRun in horizontalRuns)
        {
            if (usedRuns.Contains(hRun)) continue;
            AddLinearBooster(hRun, true, spawns);
        }

        // 3. Kalan dikey seriler (5+ -> ColorBomb, 4 -> RocketVertical)
        foreach (var vRun in verticalRuns)
        {
            if (usedRuns.Contains(vRun)) continue;
            AddLinearBooster(vRun, false, spawns);
        }

        return spawns;
    }
    
    private void AddLinearBooster(List<Tile> run, bool isHorizontal, List<BoosterSpawn> spawns)
    {
        if (run.Count < 4) return;

        Tile center = run[run.Count / 2];
        BoosterType type = run.Count >= 5
            ? BoosterType.ColorBomb
            : (isHorizontal ? BoosterType.RocketHorizontal : BoosterType.RocketVertical);

        spawns.Add(new BoosterSpawn(center.Row, center.Col, type, center.Type));
    }
}