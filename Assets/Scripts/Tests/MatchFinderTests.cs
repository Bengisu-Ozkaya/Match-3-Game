using NUnit.Framework;

public class MatchFinderTests
{
    [Test]
    public void FindMatches_HorizontalThree_ReturnsThreeTiles()
    {
        // Arrange (Hazırla)
        Board board = new Board(8, 8, false);
        board.SetTile(0, 0, TileType.Red);
        board.SetTile(0, 1, TileType.Red);
        board.SetTile(0, 2, TileType.Red);
        
        board.SetTile(2, 0, TileType.Red);
        board.SetTile(3, 1, TileType.Red);
        board.SetTile(4, 2, TileType.Red);

        MatchFinder finder = new MatchFinder();

        // Act (Çalıştır)
        var matches = finder.FindMatches(board);

        // Assert (Doğrula)
        Assert.AreEqual(3, matches.Count);
    }
}