public class BoosterSpawn
{
    public int Row { get; }
    public int Col { get; }
    public BoosterType Booster { get; }
    public TileType TileType { get; }

    public BoosterSpawn(int row, int col, BoosterType booster, TileType tileType)
    {
        Row = row;
        Col = col;
        Booster = booster;
        TileType = tileType;
    }
}