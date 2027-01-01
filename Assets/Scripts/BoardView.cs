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
    [SerializeField] private float clearDuration = 0.4f; //patlama efekti süresi
    [SerializeField] private float collapseDuration = 0.4f; //yeniden oluşup yerlerine gelme süresi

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
        
        BoosterType booster = board.GetTile(r, c).Booster;
        switch (booster)
        {
            case BoosterType.RocketHorizontal:
                view.transform.localScale = new Vector3(_defaultTileScale.x * 1.08f, _defaultTileScale.y * 0.55f, 1f);
                break;
            case BoosterType.RocketVertical:
                view.transform.localScale = new Vector3(_defaultTileScale.x * 0.55f, _defaultTileScale.y * 1.08f, 1f);
                break;
            case BoosterType.Bomb:
                view.transform.localScale = _defaultTileScale * 1.08f;
                view.color *= 0.6f; // daha koyu ton
                break;
            case BoosterType.ColorBomb:
                view.transform.localScale = _defaultTileScale * 0.85f;
                view.color = Color.white; // parlak beyaz
                break;
            default:
                view.transform.localScale = _defaultTileScale;
                break;
        }
    }

    public void Refresh(Board board)
    {
        if (_tileViews == null) return;
        
        for (int r = 0; r < board.Rows; r++)
        {
            for (int c = 0; c < board.Cols; c++)
            {
                if (_tileViews[r, c] == null) continue;
                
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

    public IEnumerator AnimateCollapse(HashSet<Tile> clearedMatches)
    {
        Dictionary<int, int> maxRowByCol = new Dictionary<int, int>();

        foreach (var tile in clearedMatches)
        {
            if (!maxRowByCol.ContainsKey(tile.Col) || tile.Row > maxRowByCol[tile.Col])
            {
                maxRowByCol[tile.Col] = tile.Row;
            }
        }

        List<Transform> fallingTiles = new List<Transform>();
        List<Vector3> targetPositions = new List<Vector3>();

        foreach (var pair in maxRowByCol)
        {
            int col = pair.Key;
            int maxRow = pair.Value;

            for (int r = 0; r <= maxRow; r++)
            {
                Transform t = _tileViews[r, col].transform;
                fallingTiles.Add(t);
                targetPositions.Add(t.position);
            }
        }

        float elapsed = 0f;
        while (elapsed < collapseDuration)
        {
            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / collapseDuration);

            for (int i = 0; i < fallingTiles.Count; i++)
            {
                Vector3 startPos = targetPositions[i] + Vector3.up * 0.8f;
                fallingTiles[i].position = Vector3.Lerp(startPos, targetPositions[i], progress);
            }

            yield return null;
        }

        for (int i = 0; i < fallingTiles.Count; i++)
        {
            fallingTiles[i].position = targetPositions[i];
        }
    }
}
