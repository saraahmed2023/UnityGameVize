using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int score = 0;
    public int lives = 3;

    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI livesText;

    // ✨ ده الجديد
    public TextMeshProUGUI finalScoreText;

    public GameObject gameOverPanel;
    public BallSpawner spawner;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        UpdateUI();
        if (gameOverPanel) gameOverPanel.SetActive(false);
    }

    public void AddScore(int amount)
    {
        score += amount;
        UpdateUI();
    }

    public void MissBall()
    {
        lives -= 1;
        UpdateUI();

        if (lives <= 0)
        {
            GameOver();
        }
    }

    void UpdateUI()
    {
        if (scoreText) scoreText.text = "Score: " + score;
        if (livesText) livesText.text = "lives: " + lives;
    }

    void GameOver()
    {
        // نوقف نزول الكور
        if (spawner) spawner.StopSpawning();

        // ✨ نكتب السكور النهائي
        if (finalScoreText)
            finalScoreText.text = "Score: " + score;

        // نعرض البانل
        if (gameOverPanel) gameOverPanel.SetActive(true);
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GoToMainMenu()
    {
        SceneManager.LoadScene("mainmenu");
    }
}