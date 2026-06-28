using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;
    public GameObject victoryPanel;

    [Header("Bandits")]
    public Bandit billyReed;
    public Bandit blackJack;
    public Bandit sheriffGraves;

    private int currentLevel = 1;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        currentLevel = PlayerPrefs.GetInt("SelectedLevel", 1);

        billyReed.gameObject.SetActive(false);

        blackJack.gameObject.SetActive(false);

        sheriffGraves.gameObject.SetActive(false);

        switch (currentLevel)
        {
            case 1:
                billyReed.gameObject.SetActive(true);
                break;

            case 2:
                blackJack.gameObject.SetActive(true);
                break;

            case 3:
                sheriffGraves.gameObject.SetActive(true);
                break;
        }
    }

    public Bandit GetCurrentBandit()
    {
        switch (currentLevel)
        {
            case 1:
                return billyReed;

            case 2:
                return blackJack;

            case 3:
                return sheriffGraves;
        }

        return null;
    }

    public void NextLevel()
    {
        currentLevel++;

        if (currentLevel == 2)
        {
            blackJack.gameObject.SetActive(true);
        }
        else if (currentLevel == 3)
        {
            sheriffGraves.gameObject.SetActive(true);
        }
        else
        {
            victoryPanel.SetActive(true);

            Time.timeScale = 0f;

        }
    }
}