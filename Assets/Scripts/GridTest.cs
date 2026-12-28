using System.Text;
using UnityEngine;

public class GridTest : MonoBehaviour
{
    [SerializeField] private BoardView boardView;
    void Start()
    {
        var random = new System.Random();

        Board board = new Board(8, 8);
        PrintBoard(board);

        boardView.Show(board);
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
}