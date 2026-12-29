using System;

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
        _tiles[row, col] = new Tile(type, row, col);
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
}
