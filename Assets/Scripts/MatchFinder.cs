using System.Collections.Generic;

public class MatchFinder
{
    public HashSet<Tile> FindMatches(Board board)
    {
        HashSet<Tile> matches = new HashSet<Tile>();

        for (int r = 0; r < board.Rows; r++)
        {
            List<Tile> run = new List<Tile>();

            for (int c = 0; c < board.Cols; c++)
            {
                Tile tile = board.GetTile(r, c);

                if (tile == null)
                {
                    if (run.Count >= 3)
                        matches.UnionWith(run);
                    run.Clear();
                }
                else if (run.Count == 0 || run[0].Type == tile.Type)
                {
                    run.Add(tile);
                }
                else
                {
                    if (run.Count >= 3)
                        matches.UnionWith(run);
                    run.Clear();
                    run.Add(tile);
                }
            }

            if (run.Count >= 3)
                matches.UnionWith(run);
        }
        
        // Dikey tarama (sütun sütun, yukarıdan aşağı)
        for (int c = 0; c < board.Cols; c++)      // ← değişti: dışta c var
        {
            List<Tile> run = new List<Tile>();    // ← her yeni sütun için boş liste

            for (int r = 0; r < board.Rows; r++)  // ← değişti: içte r var
            {
                Tile tile = board.GetTile(r, c);  // ← aynı kaldı!

                if (tile == null)
                {
                    if (run.Count >= 3)
                        matches.UnionWith(run);
                    run.Clear();
                }
                else if (run.Count == 0 || run[0].Type == tile.Type)
                {
                    run.Add(tile);
                }
                else
                {
                    if (run.Count >= 3)
                        matches.UnionWith(run);
                    run.Clear();
                    run.Add(tile);
                }
            }

            if (run.Count >= 3)
                matches.UnionWith(run);
        }

        return matches;
    }
}