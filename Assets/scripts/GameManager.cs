using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("UI - HUD")]
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI enemyCountText;

    [Header("UI - Game Over")]
    public GameObject gameOverPanel;
    public TextMeshProUGUI finalScoreText;
    public TextMeshProUGUI finalTimeText;

    private float timer = 0;
    private int score = 0;
    private float scoreTimer = 0;
    private bool gameOver = false;

    void Awake() => Instance = this;

    void Update()
    {
        if (gameOver) return;

        // Timer
        timer += Time.deltaTime;
        int minutes = (int)(timer / 60);
        int seconds = (int)(timer % 60);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);

        // Score every second
        scoreTimer += Time.deltaTime;
        if (scoreTimer >= 1f)
        {
            scoreTimer = 0;
            AddScore(10);
        }
    }

    public void AddScore(int points)
    {
        score += points;
        scoreText.text = score.ToString();
    }

  public void GameOver()
{
    gameOver = true;
    Time.timeScale = 0f;

    int minutes = (int)(timer / 60);
    int seconds = (int)(timer % 60);

    gameOverPanel.SetActive(true);
    finalScoreText.text = "YOUR SCORE: " + score;
    finalTimeText.text = string.Format("TIME SURVIVED: {0:00}:{1:00}", minutes, seconds);
}

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}