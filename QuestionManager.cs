using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class QuestionManager : MonoBehaviour
{
    public static QuestionManager Instance;

    [Header("Question UI")]
    public TextMeshProUGUI questionText;

    [Header("Revolver Bullets")]
    public Button[] bullets;

    private int correctAnswer;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        GenerateQuestion();
    }

    public void GenerateQuestion()
    {
        int num1 = Random.Range(1, 11);
        int num2 = Random.Range(1, 11);

        correctAnswer = num1 + num2;

        questionText.text = num1 + " + " + num2 + " = ?";

        int correctIndex = Random.Range(0, bullets.Length);

        for (int i = 0; i < bullets.Length; i++)
        {
            int answer;

            if (i == correctIndex)
            {
                answer = correctAnswer;
            }
            else
            {
                do
                {
                    answer = Random.Range(
                        correctAnswer - 10,
                        correctAnswer + 11
                    );
                }
                while (answer == correctAnswer);
            }

            TextMeshProUGUI answerText =
                bullets[i].GetComponentInChildren<TextMeshProUGUI>();

            if (answerText != null)
            {
                answerText.text = answer.ToString();
            }

            bullets[i].onClick.RemoveAllListeners();

            int selectedAnswer = answer;

            bullets[i].onClick.AddListener(() =>
            {
                CheckAnswer(selectedAnswer);
            });
        }
    }

    private void CheckAnswer(int answer)
    {
        if (answer == correctAnswer)
        {
            Debug.Log("Jawaban Benar");

            DuelManager.Instance.CorrectAnswer();

            // Nanti di sini kita ganti ke Bandit
        }
        else
        {
            Debug.Log("Jawaban Salah");

            DuelManager.Instance.WrongAnswer();
        }

        GenerateQuestion();
    }
}