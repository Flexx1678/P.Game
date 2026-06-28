using UnityEngine;

public class DifficultyManager : MonoBehaviour
{
    public static int GetPlayerHP()
    {
        int difficulty =
            PlayerPrefs.GetInt("Difficulty", 1);

        switch (difficulty)
        {
            case 0: // Easy
                return 5;

            case 1: // Medium
                return 4;

            case 2: // Hard
                return 3;
        }

        return 4;
    }

    public static float GetDangerTime()
    {
        int difficulty =
            PlayerPrefs.GetInt("Difficulty", 1);

        switch (difficulty)
        {
            case 0: // Easy
                return 10f;

            case 1: // Medium
                return 7f;

            case 2: // Hard
                return 3f;
        }

        return 7f;
    }
}