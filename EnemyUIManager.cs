using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EnemyUIManager : MonoBehaviour
{
    public static EnemyUIManager Instance;

    public TextMeshProUGUI enemyNameText;
    public Slider enemyHPBar;

    private void Awake()
    {
        Instance = this;
    }

    public void SetupEnemy(string enemyName, int maxHP)
    {
        enemyNameText.text = enemyName;

        enemyHPBar.maxValue = maxHP;
        enemyHPBar.value = maxHP;
    }

    public void UpdateHP(int currentHP)
    {
        enemyHPBar.value = currentHP;
    }
}