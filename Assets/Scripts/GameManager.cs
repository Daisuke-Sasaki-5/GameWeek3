using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using NUnit.Framework.Interfaces;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager instance { get; private set; }

    [Header("スコア管理")]
    [SerializeField] private int score = 0;
    [SerializeField] private TMP_Text scoreText;

    [Header("制限時間")]
    [SerializeField] private float timeLimit = 60f; // 制限時間
    [SerializeField] private TMP_Text timetext;
    private float timer;
    private bool isGameOver = false;

    [Header("スタートUI")]
    [SerializeField] private TextMeshProUGUI readytext;
    [SerializeField] private TextMeshProUGUI gotext;

    private Coroutine startRoutine;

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

    private void Start()
    {
        InitGame();
    }

    /// <summary>
    ///  ゲームの初期化
    /// </summary>
    private void InitGame()
    {
        // 現在のシーンをチェック
        if (SceneManager.GetActiveScene().name != "Game") return;

        timer = timeLimit;
        isGameOver = false;

        UpdateScoreUI();
        UpdateTimeUI();

        // UI初期化
        if (scoreText != null) scoreText.gameObject.SetActive(false);
        if (timetext != null) timetext.gameObject.SetActive(false);
        if (readytext != null) readytext.gameObject.SetActive(false);
        if (gotext != null) gotext.gameObject.SetActive(false);

        // 既存コルーチンがあれば停止
        if (startRoutine != null) StopCoroutine(startRoutine);
        startRoutine = StartCoroutine(StartGameRoutine());
    }

    private void Update()
    {
        if (isGameOver) return;

        timer -= Time.deltaTime;
        if (timer <= 0)
        {
            timer = 0;
            GameOver();
        }
        UpdateTimeUI();
    }

    // ==== READY/GO 演出 ====
    private IEnumerator StartGameRoutine()
    {
        // 時間停止
        Time.timeScale = 0f;

        if (FadeManager.instance != null)
        {
            while (!FadeManager.instance.IsFadeComplete)
            {
                yield return null;
            }
        }

        if (readytext != null)
        {
            readytext.gameObject.SetActive(true);
            yield return new WaitForSecondsRealtime(1f);
            readytext.gameObject.SetActive(false);
        }

        if (gotext != null)
        {
            gotext.gameObject.SetActive(true);
            yield return new WaitForSecondsRealtime(1f);
            gotext.gameObject.SetActive(false);
        }

        if (scoreText != null) scoreText.gameObject.SetActive(true);
        if (timetext != null) timetext.gameObject.SetActive(true);

        // ゲーム開始
        Time.timeScale = 1f;
    }


    // ==== スコア関連 ====
    public void AddScore(int amont)
    {
        // ScoreManagerにスコアを送る
        if (ScoreManager.instance != null)
        {
            ScoreManager.instance.AddScore(amont);
            score = ScoreManager.instance.Score;
        }
        UpdateScoreUI();
    }

    /// <summary>
    /// スコアテキスト変更
    /// </summary>
    private void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score:" + score;
        }
    }

    /// <summary>
    /// スコアリセット
    /// </summary>
    public void ResetScore()
    {
        score = 0;
        UpdateScoreUI();

        if (ScoreManager.instance != null) ScoreManager.instance.ResetScore();
    }


    // ==== 時間表示 ====
    private void UpdateTimeUI()
    {
        if (timetext != null)
        {
            timetext.text = "Time:" + timer.ToString("F1");
        }
    }

    /// <summary>
    /// ゲームオーバー処理
    /// </summary>
    private void GameOver()
    {
        isGameOver = true;
        Debug.Log("ゲームオーバー");
        FadeManager.instance.FadeToScene("Result");
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoad;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoad;
    }

    // ==== シーンリセット ====
    private void OnSceneLoad(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "Game")
        {
            InitGame();
        }
        else
        {
            if (scoreText != null) scoreText.gameObject.SetActive(false);
            if (timetext != null) timetext.gameObject.SetActive(false);
            if (readytext != null) readytext.gameObject.SetActive(false);
            if (gotext != null) gotext.gameObject.SetActive(false);
            Time.timeScale = 1;
        }
    }

    private IEnumerator DelayStart()
    {
        yield return null;
        StartCoroutine(StartGameRoutine());
    }
}