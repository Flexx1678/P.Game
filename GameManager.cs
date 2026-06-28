using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour

{
    public static GameManager Instance;
    public GameObject gameOverPanel;

    [Header("Player Data")]
    public int hp = 3;
    public int score = 0;

    [Header("UI")]
    public TextMeshProUGUI hpText;
    public TextMeshProUGUI scoreText;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        hp = DifficultyManager.GetPlayerHP();
        
        UpdateUI();
    }

    public void AddScore(int amount)
    {
        score += amount;
        UpdateUI();
    }

    public void LoseHP(int amount)
    {
        hp -= amount;

        if (hp < 0)
            hp = 0;

        UpdateUI();

        if (hp <= 0)
        {
            GameOver();
        }
    }

    void UpdateUI()
    {
        hpText.text = "HP : " + hp;
        scoreText.text = "Score : " + score;
    }

    void GameOver()
    {
        gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }
    public void RestartGame()
{
    Time.timeScale = 1f;

    SceneManager.LoadScene(
        SceneManager.GetActiveScene().buildIndex
    );
}
}