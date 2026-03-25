using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class MasterVolumeControl : MonoBehaviour
{
    [SerializeField] private AudioMixer audioMixer; // Assign your AudioMixer in the Inspector
    [SerializeField] private Slider volumeSlider;   // Assign your UI Slider in the Inspector

    private void Start()
    {
        // Load saved volume or set default
        float savedVolume = PlayerPrefs.GetFloat("MasterVolume", 0.75f);
        volumeSlider.value = savedVolume;
        SetVolume(savedVolume);

        // Add listener for slider changes
        volumeSlider.onValueChanged.AddListener(SetVolume);
    }

    public void SetVolume(float volume)
    {
        float dB;

        // Avoid Log10(0) — explicitly mute when slider is zero
        if (volume <= 0.0001f)
        {
            dB = -80f; // Minimum volume in dB (mute)
        }
        else
        {
            dB = Mathf.Log10(volume) * 20f;
        }

        audioMixer.SetFloat("MasterVolume", dB);
        PlayerPrefs.SetFloat("MasterVolume", volume);
    }
}
