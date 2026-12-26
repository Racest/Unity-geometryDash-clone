using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class PauseMenu : MonoBehaviour
{
    public GameObject PausePanel;
    public GameObject SettingsPanel;
    public TextMeshProUGUI BestScoreText;
    public string MainMenuSceneName = "MainMenu";
    public AudioSource MusicSource;

    private bool IsPaused = false;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (IsPaused)
                Resume();
            else
                Pause();
        }
    }

    public void Pause()
    {
        IsPaused = true;
        Time.timeScale = 0f;
        PausePanel.SetActive(true);

        AudioListener.pause = true;

        int best = PlayerPrefs.GetInt("BestScore", 0);
        BestScoreText.text = "Best: " + best + "%";
    }

    public void Resume()
    {
        IsPaused = false;
        Time.timeScale = 1f;
        PausePanel.SetActive(false);

        AudioListener.pause = false;
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(MainMenuSceneName);
    }

    public void OpenSettings()
    {
        PausePanel.SetActive(false);
        SettingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        SettingsPanel.SetActive(false);
        PausePanel.SetActive(true);
    }
}