using Simulacrum.Scripts.Managers;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

namespace Simulacrum.Scripts.Journal
{
    public class JournalSettings : MonoBehaviour
    {
        private const string PrefKeyMaster = "MasterVol01";

        [SerializeField] private Button resumeButton;
        [SerializeField] private Button leaveButton;

        [SerializeField] private Slider masterSlider;
        [SerializeField] private TMP_Text volumeValueText;
        [SerializeField] private AudioMixer mixer;
        [SerializeField] private string masterVolumeParam = "MasterVolume";

        private void Awake()
        {
            if (!PlayerPrefs.HasKey(PrefKeyMaster))
            {
                PlayerPrefs.SetFloat(PrefKeyMaster, 0.8f);
                PlayerPrefs.Save();
            }
        }

        private void OnEnable()
        {
            float v01 = PlayerPrefs.GetFloat(PrefKeyMaster);

            ApplyVolume(v01);

            if (masterSlider) masterSlider.SetValueWithoutNotify(v01);
            UpdateVolumeText(v01);

            if (resumeButton) resumeButton.onClick.AddListener(Resume);
            if (leaveButton) leaveButton.onClick.AddListener(Leave);
            if (masterSlider) masterSlider.onValueChanged.AddListener(SetMasterVolume);
        }

        private void OnDisable()
        {
            if (resumeButton) resumeButton.onClick.RemoveListener(Resume);
            if (leaveButton) leaveButton.onClick.RemoveListener(Leave);
            if (masterSlider) masterSlider.onValueChanged.RemoveListener(SetMasterVolume);
        }

        private void UpdateVolumeText(float v01)
        {
            if (!volumeValueText) return;
            volumeValueText.text = $"{Mathf.RoundToInt(Mathf.Clamp01(v01) * 100f)}";
        }

        private void SetMasterVolume(float v01)
        {
            v01 = Mathf.Clamp01(v01);
            ApplyVolume(v01);

            PlayerPrefs.SetFloat(PrefKeyMaster, v01);
            PlayerPrefs.Save();

            UpdateVolumeText(v01);
        }

        private void ApplyVolume(float v01)
        {
            if (!mixer) return;

            v01 = Mathf.Clamp(v01, 0.0001f, 1f);
            float db = Mathf.Log10(v01) * 20f;
            db = Mathf.Clamp(db, -80f, 0f);

            mixer.SetFloat(masterVolumeParam, db);
        }

        private void Leave()
        {
            GameManager.Instance.LoadMainMenu();
        }

        private void Resume()
        {
            GetComponentInParent<JournalManager>().Close();
        }

#if UNITY_EDITOR
        [ContextMenu("Reset Master Volume Pref")]
        private void ResetMasterPref()
        {
            PlayerPrefs.DeleteKey(PrefKeyMaster);
            PlayerPrefs.SetFloat(PrefKeyMaster, 0.8f);
            PlayerPrefs.Save();
            Debug.Log($"Reset {PrefKeyMaster} to 0.8");
        }
#endif
    }
}