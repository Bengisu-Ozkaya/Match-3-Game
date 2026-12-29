using System.Collections.Generic;

public class MatchFinder
{
    public HashSet<Tile> FindMatches(Board board)
    {
        HashSet<Tile> matches = new HashSet<Tile>();

        HorizontalSearch(matches, board);
        VerticalSearch(matches, board);

        return matches;
    }

    public void HorizontalSearch(HashSet<Tile> matches, Board board)
    {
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
    }

    public void VerticalSearch(HashSet<Tile> matches, Board board)
    {
        for (int c = 0; c < board.Cols; c++)      
        {
            List<Tile> run = new List<Tile>();    

            for (int r = 0; r < board.Rows; r++)  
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
    }
}