public enum TileType
{
    Red,
    Blue,
    Green,
    Yellow,
    Orange
}

public enum BoosterType
{
    None,
    RocketHorizontal, //satıdaki tüm taşlar
    RocketVertical, // sütundaki tüm taşlar
    Bomb, //L veya T şekli
    ColorBomb //Tahtada aynı renkteki (tipteki) tüm taşlar
}
public class Tile 
{
    public TileType Type { get; private set; }
    public int Row { get; private set; }
    public int Col { get; private set; }

    public void SetPosition(int row, int col)
    {
        Row = row;
        Col = col;
    }
    
    public BoosterType Booster { get; private set; } = BoosterType.None;

    public void SetBooster(BoosterType booster)
    {
        Booster = booster;
    }

    public Tile(TileType type, int row, int col)
    {
        Type = type;
        Row = row;
        Col = col;
    }
}
