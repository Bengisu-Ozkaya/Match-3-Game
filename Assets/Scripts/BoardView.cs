using UnityEngine;

public class BoardView : MonoBehaviour
{
    [SerializeField] private SpriteRenderer tilePrefab;
    private SpriteRenderer[,] _tileViews;

    public void Show(Board board)
    {
        _tileViews = new SpriteRenderer[board.Rows, board.Cols];
        
        for (int r = 0; r < board.Rows; r++)
        {
            for (int c = 0; c < board.Cols; c++)
            {
                var position = new Vector3(c, board.Rows - 1 - r, 0);
                var view = Instantiate(tilePrefab, position, Quaternion.identity, transform);
                
                _tileViews[r, c] = view;
                
                SetTileColor(board,r,c, view);
            }
        }
    }

    public void SetTileColor(Board board,int r, int c, SpriteRenderer view)
    {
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

    public void Refresh(Board board)
    {
        for (int r = 0; r < board.Rows; r++)
        {
            for (int c = 0; c < board.Cols; c++)
            {
                if(board.GetTile(r, c) == null){
                    _tileViews[r, c].enabled = false;
                }
                else
                {
                    _tileViews[r, c].enabled = true;
                    SetTileColor(board,r,c,_tileViews[r, c]);
                }
            }
        }
    }
}
