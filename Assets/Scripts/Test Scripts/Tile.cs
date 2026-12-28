public enum TileType
{
    Red,
    Blue,
    Green,
    Yellow,
    Orange
}
public class Tile 
{
    public TileType Type { get; private set; }
    public int Row { get; private set; }
    public int Col { get; private set; }

    public Tile(TileType type, int row, int col)
    {
        Type = type;
        Row = row;
        Col = col;
    }
}
