using UnityEngine;

public class BoardView : MonoBehaviour
{
    [SerializeField] private SpriteRenderer tilePrefab;

    public void Show(Board board)
    {
        for (int r = 0; r < board.Rows; r++)
        {
            for (int c = 0; c < board.Cols; c++)
            {
                var position = new Vector3(c, board.Rows - 1 - r, 0);
                var view = Instantiate(tilePrefab, position, Quaternion.identity, transform);

                var tileType = board.GetTile(r, c).Type;
                switch (tileType)
                {
                    case TileType.Red:
                        view.color = Color.red;
                        break;
                    case TileType.Blue:
                        view.color = Color.blue;
                        break;
                    case TileType.Green:
                        view.color = Color.green;
                        break;
                    case TileType.Yellow:
                        view.color = Color.yellow;
                        break;
                    case TileType.Orange:
                        view.color = new Color(1f, 0.5f, 0f); 
                        break;
                }
            }
        }
    }
}
