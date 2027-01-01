using System.Collections.Generic;

public class RocketEffect : IBoosterEffect
{
    private readonly bool _isHorizontal;

    public RocketEffect(bool isHorizontal)
    {
        _isHorizontal = isHorizontal;
    }

    public HashSet<Tile> GetAffectedTiles(Board board, int row, int col, TileType targetType)
    {
        HashSet<Tile> affected = new HashSet<Tile>();

        if (_isHorizontal)
        {
            for (int c = 0; c < board.Cols; c++)
            {
                Tile tile = board.GetTile(row, c);
                if (tile != null)
                    affected.Add(tile);
            }
        }
        else
        {
            for (int r = 0; r < board.Rows; r++)
            {
                Tile tile = board.GetTile(r, col);
                if (tile != null)
                    affected.Add(tile);
            }
        }

        return affected;
    }
}