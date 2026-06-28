using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DuelManager : MonoBehaviour
{
public static DuelManager Instance;
public ParticleSystem playerMuzzleFlash;
public ParticleSystem enemyMuzzleFlash;

[Header("UI")]
public GameObject questionPanel;
public GameObject answerWheel;

public TextMeshProUGUI countdownText;

[Header("Damage Flash")]
public Image damageFlash;

[Header("Settings")]
public float dangerTime = 8f;

private float currentTime = 0f;
private bool duelActive = false;

private void Awake()
{
    Instance = this;
}

private void Start()
{
    dangerTime = DifficultyManager.GetDangerTime();

    Debug.Log("Danger Time = " + dangerTime);

    Color c = damageFlash.color;
    c.a = 0f;
    damageFlash.color = c;

    StartCoroutine(StartDuel());
}

private void Update()
{
    if (!duelActive)
        return;

    currentTime += Time.deltaTime;

    if (currentTime >= dangerTime)
    {
        TimeOut();
    }
}

IEnumerator StartDuel()
{
    duelActive = false;

    questionPanel.SetActive(false);
    answerWheel.SetActive(false);

    countdownText.gameObject.SetActive(true);

    countdownText.text = "3";
    yield return new WaitForSeconds(1f);

    countdownText.text = "2";
    yield return new WaitForSeconds(1f);

    countdownText.text = "1";
    yield return new WaitForSeconds(1f);

    countdownText.text = "DRAW!";
    yield return new WaitForSeconds(1f);

    countdownText.gameObject.SetActive(false);

    questionPanel.SetActive(true);
    answerWheel.SetActive(true);

    QuestionManager.Instance.GenerateQuestion();

    currentTime = 0f;
    duelActive = true;
}

void TimeOut()
{
    AudioManager.Instance.PlaySFX(AudioManager.Instance.enemyGunshot);
    
    if(enemyMuzzleFlash != null)
    {
        enemyMuzzleFlash.Play();
    }

    StartCoroutine(FlashDamage());

    duelActive = false;

    Debug.Log("Terlambat Menjawab!");

    GameManager.Instance.LoseHP(1);

    StartCoroutine(StartDuel());
}

public void CorrectAnswer()
{
    AudioManager.Instance.PlaySFX(AudioManager.Instance.playerGunshot);

    if(playerMuzzleFlash != null)
    {
        playerMuzzleFlash.Play();
    }

    Bandit currentBandit =
        LevelManager.Instance.GetCurrentBandit();

    if (currentBandit != null)
    {
        currentBandit.TakeDamage();
    }

    duelActive = false;

    Debug.Log("Jawaban Benar");

    StartCoroutine(StartDuel());
}

public void WrongAnswer()
{
    AudioManager.Instance.PlaySFX(AudioManager.Instance.enemyGunshot);

    if(enemyMuzzleFlash != null)
    {
        enemyMuzzleFlash.Play();
    }

    StartCoroutine(FlashDamage());

    duelActive = false;

    Debug.Log("Jawaban Salah");

    GameManager.Instance.LoseHP(1);

    StartCoroutine(StartDuel());
}

IEnumerator FlashDamage()
{
    Color c = damageFlash.color;

    c.a = 0.6f;
    damageFlash.color = c;

    yield return new WaitForSeconds(0.15f);

    c.a = 0f;
    damageFlash.color = c;
}

}
