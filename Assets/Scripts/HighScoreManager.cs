
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HighScoreManager : MonoBehaviour
{
    public TMP_Text HighScoreText;

    private int highScore;
    private string highScoreName;

    void Start()
    {
        highScore = PlayerPrefs.GetInt("HighScore", 0);
        highScoreName = PlayerPrefs.GetString("HighScoreName", "Nobody");

        UpdateHighScoreDisplay();
    }

    public void CheckHighScore(int currentScore, string playerName)
    {
        if (currentScore > highScore)
        {
            highScore = currentScore;
            highScoreName = playerName;

            PlayerPrefs.SetInt("HighScore", highScore);
            PlayerPrefs.SetString("HighScoreName", highScoreName);
            PlayerPrefs.Save();

            UpdateHighScoreDisplay();
        }
    }

    void UpdateHighScoreDisplay()
    {
        HighScoreText.text = "Best Score : " + highScoreName + " : " + highScore;
    }
}
