using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    /// <summary>
    /// スコアの追加とリセット
    /// </summary>
    public static ScoreManager instance;
    public int Score { get; private set; }

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void ResetScore()
    {

        Score = 0;
    }

    public void AddScore(int amont)
    {
        Score += amont;
    }
}