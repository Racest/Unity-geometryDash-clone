using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class AudioSettings : MonoBehaviour
{
    public AudioMixer audioMixer;
    public Slider volumeSlider;

    private void Start()
    {
        // Load saved volume
        float volume = PlayerPrefs.GetFloat("MasterVolume", 1f);

        volumeSlider.value = volume;

        SetVolume(volume);
    }

    public void SetVolume(float volume)
    {
        // Convert slider value (0-1) to decibels
        audioMixer.SetFloat("MasterVolume", Mathf.Log10(volume) * 20);

        PlayerPrefs.SetFloat("MasterVolume", volume);
        PlayerPrefs.Save();
    }
}