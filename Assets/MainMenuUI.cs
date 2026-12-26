using UnityEngine;
using TMPro;

public class MainMenuUI : MonoBehaviour
{
    public TextMeshProUGUI BestScoreText;

    private void Start()
    {
        UpdateBestScoreText();
    }

    private void UpdateBestScoreText()
    {
        int best = PlayerPrefs.GetInt("BestScore", 0);
        BestScoreText.text = "Best: " + best + "%";
    }

    public void ResetBestScore()
    {
        PlayerPrefs.DeleteKey("BestScore");
        PlayerPrefs.Save();
        UpdateBestScoreText();
    }
}