using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject levelPanel;
    public GameObject difficultyPanel;
    public GameObject aboutPanel;

    public void PlayGame()
    {
        SceneManager.LoadScene("MainGame");
    }

    //========================
    // LEVEL
    //========================

    public void OpenLevelPanel()
    {
        levelPanel.SetActive(true);
    }

    public void CloseLevelPanel()
    {
        levelPanel.SetActive(false);
    }

    public void SelectLevel(int level)
    {
        PlayerPrefs.SetInt("SelectedLevel", level);
        PlayerPrefs.Save();

        Debug.Log("Selected Level: " + level);

        SceneManager.LoadScene("MainGame");
    }

    //========================
    // DIFFICULTY
    //========================

    public void OpenDifficultyPanel()
    {
        difficultyPanel.SetActive(true);
    }

    public void CloseDifficultyPanel()
    {
        difficultyPanel.SetActive(false);
    }

    public void SelectDifficulty(int difficulty)
    {
        PlayerPrefs.SetInt("Difficulty", difficulty);
        PlayerPrefs.Save();

        Debug.Log("Difficulty: " + difficulty);

        difficultyPanel.SetActive(false);
    }

    //========================
    // ABOUT
    //========================

    public void OpenAboutPanel()
    {
        aboutPanel.SetActive(true);
    }

    public void CloseAboutPanel()
    {
        aboutPanel.SetActive(false);
    }

    //========================
    // EXIT
    //========================

    public void ExitGame()
    {
        Debug.Log("Quit Game");
        Application.Quit();
    }
}