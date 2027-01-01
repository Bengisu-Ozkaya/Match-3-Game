using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum BoardState
{
    Idle, //bekleme
    Swapping, //takas-yer değiştirme
    Clearing, // patlama
    Collapsing // düşme - dolum
}

public class BoardController : MonoBehaviour
{
    public BoardState CurrentState { get; private set; } = BoardState.Idle;
    
    public ScoreManager ScoreManager { get; } = new ScoreManager();
    
    public event Action<BoardState> OnStateChanged;
    public event Action<Board> OnBoardUpdated;
    
    [SerializeField] private BoardView boardView;
    [SerializeField] private InputHandler inputHandler;
    
    private Board _board;
    private MatchFinder _matchFinder = new MatchFinder();
    
    private readonly Dictionary<BoosterType, IBoosterEffect> _boosterEffects =
        new Dictionary<BoosterType, IBoosterEffect>
        {
            { BoosterType.RocketHorizontal, new RocketEffect(true) },
            { BoosterType.RocketVertical, new RocketEffect(false) },
            { BoosterType.Bomb, new BombEffect() },
            { BoosterType.ColorBomb, new ColorBombEffect() }
        };
    
    void Start()
    {
        _board = new Board(8, 8);
        boardView.Show(_board);
        
        inputHandler.Initialize(_board.Rows, _board.Cols);
        inputHandler.OnSwipe += HandleSwipe;
    }
    
    private void SetState(BoardState newState)
    {
        CurrentState = newState;
        OnStateChanged?.Invoke(newState);
        Debug.Log($"State: {newState}");
    }
    
    private void HandleSwipe(int r1, int c1, int r2, int c2)
    {
        if(CurrentState != BoardState.Idle) return;
        
        StartCoroutine(ProcessMove(r1, c1, r2, c2));
    }

    IEnumerator ProcessMove(int r1, int c1, int r2, int c2)
    {
        if (!_board.AreAdjacent(r1, c1, r2, c2))
            yield break;

        SetState(BoardState.Swapping);
        yield return StartCoroutine(boardView.AnimateSwap(r1, c1, r2, c2));

        bool swapped = _board.TrySwap(r1, c1, r2, c2, _matchFinder);
        if (!swapped)
        {
            Debug.Log("Eşleşme yok, geri alındı!");
            yield return StartCoroutine(boardView.AnimateSwap(r1, c1, r2, c2));
            SetState(BoardState.Idle);
            yield break;
        }
        
        OnBoardUpdated?.Invoke(_board);

        int chainStep = 0;

        while (true)
        {
            var matches = _matchFinder.FindMatches(_board);
            if (matches.Count == 0)
                break;
            
            var spawns = _matchFinder.FindBoosterSpawns(_board);
            ExpandWithBoosters(matches);

            chainStep++;
            ScoreManager.AddMatchScore(matches.Count, chainStep);
            Debug.Log($"Zincir x{chainStep}: {matches.Count} taş patladı! Toplam Skor: {ScoreManager.Score}");

            SetState(BoardState.Clearing);
            yield return StartCoroutine(boardView.AnimateClear(matches)); //önce küçülsün!
            _board.ClearMatches(matches);
            foreach (var spawn in spawns)
            {
                _board.SetTile(spawn.Row, spawn.Col, spawn.TileType);
                _board.GetTile(spawn.Row, spawn.Col).SetBooster(spawn.Booster);
            }
            OnBoardUpdated?.Invoke(_board);

            SetState(BoardState.Collapsing);
            _board.CollapseColumns();
            _board.RefillEmpty();
            OnBoardUpdated?.Invoke(_board);
            yield return StartCoroutine(boardView.AnimateCollapse(matches));
        }

        SetState(BoardState.Idle);
    }
    
    private void ExpandWithBoosters(HashSet<Tile> matches)
    {
        Queue<Tile> queue = new Queue<Tile>(matches);

        while (queue.Count > 0)
        {
            Tile tile = queue.Dequeue();
            if (tile == null || tile.Booster == BoosterType.None)
                continue;

            if (_boosterEffects.TryGetValue(tile.Booster, out IBoosterEffect effect))
            {
                var extra = effect.GetAffectedTiles(_board, tile.Row, tile.Col, tile.Type);
                foreach (var e in extra)
                {
                    // HashSet.Add yalnızca daha önce eklenmemişse true döner -> sonsuz döngü olmaz!
                    if (matches.Add(e))
                    {
                        queue.Enqueue(e);
                    }
                }
            }
        }
    }
    
    private void OnDestroy()
    {
        if (inputHandler != null)
            inputHandler.OnSwipe -= HandleSwipe;
    }
}
