using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MinigameTimer : MonoBehaviour
{
    public float timeLimit = 45f;

    [Header("UI")]
    public TMP_Text timerText; // Drag your TextMeshProUGUI component here

    [Header("Scenes")]
    public int successSceneIndex = 1;
    public int failSceneIndex = 2;

    float timeLeft;
    bool finished = false;

    void Start()
    {
        timeLeft = timeLimit;
        UpdateTimerUI();
    }

    void Update()
    {
        if (finished) return;

        timeLeft -= Time.deltaTime;
        if (timeLeft < 0f) timeLeft = 0f;

        UpdateTimerUI();

        if (timeLeft <= 0f)
        {
            SceneManager.LoadScene(failSceneIndex);
        }
    }

    void UpdateTimerUI()
    {
        if (timerText != null)
        {
            timerText.text = Mathf.CeilToInt(timeLeft).ToString();
        }
    }

    // Called from MedicMinigame when bandage is applied
    public void MarkMinigameFinished()
    {
        if (finished) return;
        finished = true;
        SceneManager.LoadScene(successSceneIndex);
    }
}
