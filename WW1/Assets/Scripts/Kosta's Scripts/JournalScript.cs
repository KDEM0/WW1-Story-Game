using UnityEngine;
using UnityEngine.SceneManagement;

public class JournalScript : MonoBehaviour
{
    public static bool isPaused = false;

    [Header("Journal Pages (assign in Inspector)")]
    public GameObject JournalMapUI;
    public GameObject JournalQuestsUI;
    public GameObject JournalJournalingUI;
    public GameObject JournalSettingsUI;
    public GameObject CompassHand;

    // Optional: number keys to switch pages while paused
    [Header("Hotkeys (optional)")]
    public KeyCode toggleKey = KeyCode.Tab; // open/close the journal

    void Start()
    {
        // Ensure game starts unpaused and UI hidden
        Time.timeScale = 1.0f;
        HideAllPages();
        isPaused = false;
        LockCursor(true);
    }

    void Update()
    {
        if (Input.GetKeyDown(toggleKey) && !MinigamePanel.isMinigameGloballyActive)
        {
            if (isPaused) ResumeGame();
            else PauseGame();
        }

        // Optional quick switching while paused
        if (!isPaused) return;

        if (Input.GetKeyDown(KeyCode.Alpha1)) SwitchMap();
        if (Input.GetKeyDown(KeyCode.Alpha2)) SwitchQuests();
        if (Input.GetKeyDown(KeyCode.Alpha3)) SwitchJournaling();
        if (Input.GetKeyDown(KeyCode.Alpha4)) SwitchSettings();
    }

    public void ResumeGame()
    {
        HideAllPages();
        isPaused = false;
        CompassHand.SetActive(true);
        Time.timeScale = 1f;
        LockCursor(true);
    }

    public void PauseGame()
    {
        // Show default page when opening
        ShowPage(JournalMapUI);
        isPaused = true;
        Time.timeScale = 0f;
        CompassHand.SetActive(false);
        LockCursor(false);
    }

    public void LeaveGame()
    {
        SceneManager.LoadScene("MainMenu");
    }


    // ----- Page switching (wire these to your 4 buttons) -----
    public void SwitchMap() => ShowPage(JournalMapUI);
    public void SwitchQuests() => ShowPage(JournalQuestsUI);
    public void SwitchJournaling() => ShowPage(JournalJournalingUI);
    public void SwitchSettings() => ShowPage(JournalSettingsUI);

    // ----- Helpers -----
    void ShowPage(GameObject target)
    {
        HideAllPages();
        if (target != null) target.SetActive(true);
    }

    void HideAllPages()
    {
        if (JournalMapUI) JournalMapUI.SetActive(false);
        if (JournalQuestsUI) JournalQuestsUI.SetActive(false);
        if (JournalJournalingUI) JournalJournalingUI.SetActive(false);
        if (JournalSettingsUI) JournalSettingsUI.SetActive(false);
    }

    void LockCursor(bool locked)
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }
}