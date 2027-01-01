using System;
using System.Collections.Generic;

public class Board 
{
    private readonly Tile[,] _tiles;
    private readonly System.Random _random = new System.Random();

    public int Rows => _tiles.GetLength(0); //satır sayısı
    public int Cols => _tiles.GetLength(1); //sütun sayısı

    public Board(int rows, int cols, bool fillBoard = true)
    {
        if (rows <= 0)
            throw new ArgumentOutOfRangeException(nameof(rows), "Satır sayısı 0'dan büyük olmalıdır.");
        if (cols <= 0)
            throw new ArgumentOutOfRangeException(nameof(cols), "Sütun sayısı 0'dan büyük olmalıdır.");

        _tiles = new Tile[rows, cols];

        if (fillBoard)
        {
            Fill();
        }
    }
    

    public Tile GetTile(int row, int col)
    {
        if (!IsInBounds(row, col))
        {
            throw new ArgumentOutOfRangeException("Girilen değerler sınırlar içerisinde olmalıdır.");

            
        }
        return _tiles[row, col];
    }

    public void SetTile(int row, int col, TileType type)
    {
        if (!IsInBounds(row, col))
            throw new ArgumentOutOfRangeException("Girilen değerler sınırlar içerisinde olmalıdır.");
        
        _tiles[row, col] = new Tile(type, row, col);
    }

    public void ClearMatches(HashSet<Tile> matches)
    {
        if (matches == null) return;

        foreach (var tile in matches)
        {
            if (tile == null) continue;
            _tiles[tile.Row, tile.Col] = null;
        }
    }

    public void CollapseColumns()
    {
        for (int c = 0; c < Cols; c++)
        {
            int writeRow = Rows - 1;

            for (int r = Rows - 1; r >= 0; r--)
            {
                Tile tile = _tiles[r, c];
                if (tile != null)
                {
                    if (r != writeRow)
                    {
                        _tiles[writeRow, c] = tile;
                        _tiles[r, c] = null;
                        tile.SetPosition(writeRow, c);
                    }

                    writeRow--;
                }
            }
        }
    }

    public void RefillEmpty()
    {
        for (int r = 0; r < Rows; r++)
        {
            for (int c = 0; c < Cols; c++)
            {
                if (_tiles[r, c] == null)
                {
                    TileType randomType = (TileType)_random.Next(0, 5);
                    _tiles[r, c] = new Tile(randomType, r, c);
                }
            }
        }
    }

    private void Fill()
    {
        for (int r = 0; r < Rows; r++)
        {
            for (int c = 0; c < Cols; c++)
            {
                TileType randomType;

                do
                {
                    randomType = (TileType)_random.Next(0, 5);
                }
                while (ControlTilesMatch(r, c, randomType));

                _tiles[r, c] = new Tile(randomType, r, c);
            }
        }
    }

    private bool ControlTilesMatch(int row, int col,TileType type)
    {
        bool horizontal = col >= 2
        && _tiles[row, col - 1].Type == type
        && _tiles[row, col - 2].Type == type;

        bool vertical = row >= 2
        && _tiles[row - 1, col].Type == type
        && _tiles[row - 2, col].Type == type;


        return horizontal ||vertical;
    }
    
    public bool IsInBounds(int row, int col)
    {
        return row >= 0 && row < Rows && col >= 0 && col < Cols;
    }

    public bool AreAdjacent(int r1, int c1, int r2, int c2)
    {
        //Boardın sınırları içerisindeler mi
        if (!IsInBounds(r1, c1) || !IsInBounds(r2, c2))
            return false;
        
        //Değiştirmek istenenler birbirlerine komşu mu
        return Math.Abs(r1 - r2) + Math.Abs(c1 - c2) == 1;
    }

    public void SwapTiles(int r1, int c1, int r2, int c2)
    {
        if (AreAdjacent(r1, c1, r2, c2))
        {
            //Taşların yelerini değiştir
            Tile temp = _tiles[r1, c1];
            _tiles[r1, c1] = _tiles[r2, c2];
            _tiles[r2, c2] = temp;
            
            //Taşların konumunu güncelle
            _tiles[r1, c1]?.SetPosition(r1, c1);
            _tiles[r2, c2]?.SetPosition(r2, c2);
        }
    }

    public bool TrySwap(int r1, int c1, int r2, int c2, MatchFinder matchFinder)
    {
        // Kareler komşu mu diye kontrol et
        if (AreAdjacent(r1,c1,r2,c2))
        {
            //Değişritilmek istenen karelerin yerini değiştir
            SwapTiles(r1,c1,r2,c2);
            
            HashSet<Tile> matchSet = matchFinder.FindMatches(board: this);

            if (matchSet != null && matchSet.Count > 0)
            {
                //Yer değişince eşleşme bulundu
                return true;
            }
            else
            {
                //Yer değiştirmede eşleşme bulunamadı geri eski yerlerine dönsün
                SwapTiles(r1, c1, r2, c2);
                return false;
            }
        }
        else
        {
            //Komşu değiller veya sınırların dışında
            return false;
        }
    }
}
