using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoardView : MonoBehaviour
{
    [SerializeField] private BoardController boardController;
    
    [SerializeField] private SpriteRenderer tilePrefab;
    private SpriteRenderer[,] _tileViews;
    
    private Vector3 _defaultTileScale;
    
    [SerializeField] private float swapDuration = 0.4f; //yer değiştirme animasyon süresi
    [SerializeField] private float clearDuration = 0.25f; //patlama efekti süresi

    public void Show(Board board)
    {
        _defaultTileScale = tilePrefab.transform.localScale;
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
    
    private void OnEnable()
    {
        boardController.OnBoardUpdated += Refresh;
    }

    private void OnDisable()
    {
        boardController.OnBoardUpdated -= Refresh;
    }

    public IEnumerator AnimateSwap(int r1, int c1, int r2, int c2)
    {
        //Yer değiştirecek iki taşın başlangıç konumları
        Transform tileA = _tileViews[r1, c1].transform;
        Transform tileB = _tileViews[r2, c2].transform;

        Vector3 posA = tileA.position;
        Vector3 posB = tileB.position;
        
        float elapsed = 0f; //Animasyon başlayalı kaç saniye geçtiğini tutar
        while (elapsed < swapDuration)
        {
            elapsed += Time.deltaTime; //bir önceki kareden bu yana geçen zaman
            float t = Mathf.Clamp01(elapsed / swapDuration); //Animasyonun yüzde kaçında olduğunu tutuyor

            //posA -> posB konumuna
            //posB -> posA konumuna
            //Yavaşça kayması
            tileA.position = Vector3.Lerp(posA, posB, t);
            tileB.position = Vector3.Lerp(posB, posA, t);

            yield return null; // Bu karelik iş bitti, ekranı çiz ve bir sonraki karede kalınan yerden devam et
        }
        
        //Animasyon bittiğinde iki kareyi yerlerine geri konumlandır.
        tileA.position = posA;
        tileB.position = posB;
    }

    public IEnumerator AnimateClear(HashSet<Tile> matches)
    {
        float elapsed = 0f;

        while (elapsed < clearDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / clearDuration);
            Vector3 scale = Vector3.Lerp(_defaultTileScale, Vector3.zero, t);
            foreach (var tile in matches)
            {
                _tileViews[tile.Row, tile.Col].transform.localScale = scale;
            }
            
            yield return null;
        }
        
        foreach (var tile in matches)
        {
            _tileViews[tile.Row, tile.Col].transform.localScale = _defaultTileScale;
        }
    }
}
