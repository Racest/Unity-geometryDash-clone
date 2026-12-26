using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ProgressBar : MonoBehaviour
{
    public Transform Player;
    public Slider ProgressSlider;
    public TextMeshProUGUI ProgressText;
    public float LevelStartX = 0f;
    public float LevelEndX = 100f;

    private void Update()
    {
        if (Player == null) return;

        float progress = (Player.position.x - LevelStartX) / (LevelEndX - LevelStartX);
        progress = Mathf.Clamp01(progress);

        ProgressSlider.value = progress;
        int percent = Mathf.RoundToInt(progress * 100f);
        ProgressText.text = percent + "%";

        // Save best score
        int best = PlayerPrefs.GetInt("BestScore", 0);
        if (percent > best)
        {
            PlayerPrefs.SetInt("BestScore", percent);
            PlayerPrefs.Save();
        }
    }
}