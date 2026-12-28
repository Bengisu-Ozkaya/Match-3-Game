public class Board 
{
    private readonly Tile[,] tiles;
    private readonly System.Random random = new System.Random();

    public int Rows => tiles.GetLength(0); //satýr sayýsý
    public int Cols => tiles.GetLength(1); //sütun sayýsý

    public Board(int rows, int cols)
    {
        tiles = new Tile[rows, cols];
        Fill();
    }

    public Tile GetTile(int row, int col) => tiles[row, col];

    private void Fill()
    {
        for (int r = 0; r < Rows; r++)
        {
            for (int c = 0; c < Cols; c++)
            {
                TileType randomType;

                do
                {
                    randomType = (TileType)random.Next(0, 5);
                }
                while (ControlTilesMatch(r, c, randomType));

                tiles[r, c] = new Tile(randomType, r, c);
            }
        }
    }

    private bool ControlTilesMatch(int row, int col,TileType type)
    {
        bool horizontal = col >= 2
        && tiles[row, col - 1].Type == type
        && tiles[row, col - 2].Type == type;

        bool vertical = row >= 2
        && tiles[row - 1, col].Type == type
        && tiles[row - 2, col].Type == type;


        return horizontal ||vertical;
    }
}
