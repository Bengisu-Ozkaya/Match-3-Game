using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColorBombEffect : IBoosterEffect
{
    public HashSet<Tile> GetAffectedTiles(Board board, int row, int col, TileType targetType)
    {
        HashSet<Tile> affected = new HashSet<Tile>();

        
        for (int r = 0 ; r < board.Rows; r++) 
        { 
            for (int c = 0 ; c < board.Cols; c++)
            {
                Tile tile = board.GetTile(r, c);
                if (tile != null && tile.Type == targetType)
                { 
                    affected.Add(tile);
                }
            }
        }
        
        //Renk küresinin kendisini de patlat
        Tile self = board.GetTile(row, col);
        if (self != null)
        {
            affected.Add(self);
        }

        return affected;
    }
}
