using UnityEngine;

public class Bandit : MonoBehaviour
{
    public string banditName;

    public int maxHP = 3;

    private int currentHP;

    private void Start()
    {
        currentHP = maxHP;
        EnemyUIManager.Instance.SetupEnemy(banditName, maxHP);
    }

    public void TakeDamage()
    {
        currentHP--;

        EnemyUIManager.Instance.UpdateHP(currentHP);

        Debug.Log(
            banditName +
            " HP : " +
            currentHP +
            "/" +
            maxHP
        );

        if(currentHP <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log(banditName + " Kalah");

        Destroy(gameObject);

        GameManager.Instance.AddScore(100);

        LevelManager.Instance.NextLevel();
    }
}