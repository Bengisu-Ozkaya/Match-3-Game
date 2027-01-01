using System.Collections.Generic;

public interface IBoosterEffect
{
    HashSet<Tile> GetAffectedTiles(Board board, int row, int col, TileType targetType);
}