using System.Text;
using UnityEngine;

public class GridTest : MonoBehaviour
{
    [SerializeField] private BoardView boardView;
    
    [SerializeField] private InputHandler inputHandler;
    private Board _board;
    private MatchFinder _matchFinder = new MatchFinder();
    
    void Start()
    {
        var random = new System.Random();

        _board = new Board(8, 8);
        boardView.Show(_board);
        
        inputHandler.Initialize(_board.Rows, _board.Cols);
        inputHandler.OnSwipe += HandleSwipe;
    }
    private void PrintBoard(Board board)
    {
        var output = new StringBuilder();

        for (int row = 0; row < board.Rows; row++)
        {
            for (int col = 0; col < board.Cols; col++)
            {
                var tileType = board.GetTile(row, col).Type;
                
                switch(tileType)
                {
                    case TileType.Red:
                        output.Append("R ");
                        break;
                    case TileType.Blue:
                        output.Append("B ");
                        break;
                    case TileType.Green:
                        output.Append("G ");
                        break;
                    case TileType.Yellow:
                        output.Append("Y ");
                        break;
                    case TileType.Orange:
                        output.Append("O ");
                        break;
                }

            }
            output.AppendLine();
        }

        Debug.Log(output.ToString());
    }
    
    private void HandleSwipe(int r1, int c1, int r2, int c2)
    {
        bool swapped = _board.TrySwap(r1, c1, r2, c2, _matchFinder);
        if (!swapped)
        {
            Debug.Log("Eşleşme yok, geri alındı!");
            return;
        }

        int chainStep = 0;

        while (true)
        {
            var matches = _matchFinder.FindMatches(_board);
            if (matches.Count == 0)
                break;

            chainStep++;
            int gainedScore = matches.Count * 10 * chainStep;
            Debug.Log($"Zincir x{chainStep}: {matches.Count} taş patladı! (+{gainedScore} puan)");

            _board.ClearMatches(matches);
            _board.CollapseColumns();
            _board.RefillEmpty();
        }

        boardView.Refresh(_board);
    }
    
    private void OnDestroy()
    {
        if (inputHandler != null)
            inputHandler.OnSwipe -= HandleSwipe;
    }
}