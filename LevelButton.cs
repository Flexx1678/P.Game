using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LevelButton : MonoBehaviour
{
    public int levelNumber;
    public Button button;

    private void Start()
    {
        int unlockedLevel = PlayerPrefs.GetInt("UnlockedLevel", 1);

        if (levelNumber > unlockedLevel)
        {
            button.interactable = false;
        }

        button.onClick.AddListener(SelectLevel);
    }

    void SelectLevel()
    {
        PlayerPrefs.SetInt("SelectedLevel", levelNumber);

        SceneManager.LoadScene("MainGame_Level1");
    }
}