using System.Collections.Generic;

public class BombEffect : IBoosterEffect
{
    public HashSet<Tile> GetAffectedTiles(Board board, int row, int col, TileType targetType)
    {
        HashSet<Tile> affected = new HashSet<Tile>();
        
        for (int r = row - 1; r <= row + 1; r++)
        {
            for (int c = col - 1; c <= col + 1; c++)
            {
                if (board.IsInBounds(r,c) && board.GetTile(r, c) != null)
                {
                    affected.Add(board.GetTile(r, c));
                }
            }
        }
        return affected;
    }
}
