using NUnit.Framework;

public class MatchFinderTests
{
    [Test]
    public void FindMatches_HorizontalThree_ReturnsThreeTiles()
    {
        // Arrange (Hazırla)
        Board board = new Board(8, 8, false);
        board.SetTile(5, 2, TileType.Red);
        board.SetTile(5, 3, TileType.Red);
        board.SetTile(5, 4, TileType.Red);

        MatchFinder finder = new MatchFinder();

        // Act (Çalıştır)
        var matches = finder.FindMatches(board);

        // Assert (Doğrula)
        Assert.AreEqual(3, matches.Count);
    }
    
    [Test]
    public void FindMatches_LShape_ReturnsFiveUniqueTiles()
    {
        Board board = new Board(8, 8, false);
        board.SetTile(1, 0, TileType.Red);
        board.SetTile(1, 1, TileType.Red);
        board.SetTile(1, 2, TileType.Red);
        board.SetTile(2, 2, TileType.Red);
        board.SetTile(3, 2, TileType.Red);
        

        MatchFinder finder = new MatchFinder();

        // Act (Çalıştır)
        var matches = finder.FindMatches(board);

        // Assert (Doğrula)
        Assert.AreEqual(5, matches.Count);
    }
    
    [Test]
    public void FindMatches_BrokenByNull_ReturnsZero()
    {
        Board board = new Board(8, 8, false);
        board.SetTile(2, 0, TileType.Red);
        board.SetTile(2, 1, TileType.Red);
        board.SetTile(2, 3, TileType.Red);
        board.SetTile(2, 4, TileType.Red);

        MatchFinder finder = new MatchFinder();

        // Act (Çalıştır)
        var matches = finder.FindMatches(board);

        // Assert (Doğrula)
        Assert.AreEqual(0, matches.Count);
    }
    
    [Test]
    public void FindMatches_AtRowAndColEnd_ReturnsSixTiles()
    {
        Board board = new Board(8, 8, false);
        //aynı satırda son elemanlarda eşleşme
        board.SetTile(4, 5, TileType.Red);
        board.SetTile(4, 6, TileType.Red);
        board.SetTile(4, 7, TileType.Red);
        
        //aynı sütunda son elemanlarda eşleşme
        board.SetTile(5, 2, TileType.Red);
        board.SetTile(6, 2, TileType.Red);
        board.SetTile(7, 2, TileType.Red);

        MatchFinder finder = new MatchFinder();

        // Act (Çalıştır)
        var matches = finder.FindMatches(board);

        // Assert (Doğrula)
        Assert.AreEqual(6, matches.Count);
    }
    
    [Test]
    public void FindMatches_TShape_ReturnsFiveUniqueTiles()
    {
        Board board = new Board(8, 8, false);
        board.SetTile(1, 5, TileType.Red);
        board.SetTile(1, 6, TileType.Red);
        board.SetTile(1, 7, TileType.Red);
        board.SetTile(2, 6, TileType.Red);
        board.SetTile(3, 6, TileType.Red);
        board.SetTile(4, 6, TileType.Red);
        

        MatchFinder finder = new MatchFinder();

        // Act (Çalıştır)
        var matches = finder.FindMatches(board);

        // Assert (Doğrula)
        Assert.AreEqual(6, matches.Count);
    }
}