using System;

public class ScoreManager
{
    public int Score { get; private set; }
    public event Action<int> OnScoreChanged;

    public void AddMatchScore(int tileCount, int chainStep)
    {
        if (tileCount <= 0 || chainStep <= 0)
            return;

        Score += tileCount * 10 * chainStep;
        OnScoreChanged?.Invoke(Score);
    }

    public void Reset()
    {
        Score = 0;
        OnScoreChanged?.Invoke(Score);
    }
}