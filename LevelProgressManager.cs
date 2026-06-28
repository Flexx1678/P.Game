using UnityEngine;
using UnityEngine.SceneManagement;


public class LevelProgressManager : MonoBehaviour
{
    public static LevelProgressManager Instance;

    public GameObject levelCompletePanel;

    public GameObject victoryPanel;

    private void Awake()
    {
        Instance = this;
    }

    public void CompleteLevel()
    {
        int currentLevel =
            PlayerPrefs.GetInt("SelectedLevel", 1);

        int unlockedLevel =
            PlayerPrefs.GetInt("UnlockedLevel", 1);

        if (currentLevel >= unlockedLevel)
        {
            PlayerPrefs.SetInt(
                "UnlockedLevel",
                currentLevel + 1
            );

            PlayerPrefs.Save();
        }

        Debug.Log("Level " + currentLevel + " Selesai");

        Time.timeScale = 0f;

        if (currentLevel == 3)
        {
            victoryPanel.SetActive(true);
        }
        else
        {
            levelCompletePanel.SetActive(true);
        }
    }

    public void BackToMenu()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene("MainMenu");
    }
}