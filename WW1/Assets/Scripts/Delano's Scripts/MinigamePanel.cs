using System.Collections;
using Minigame_Synthesis;
using UnityEngine;
using UnityEngine.UI;

public class MinigamePanel : Minigame
{
    public static bool isMinigameGloballyActive;

    [Header("References")] public Slider timerSlider;

    public float timerDuration = 10f;

    [Header("Fade Settings")] public float fadeDuration = 0.5f;

    [Header("Wiring")] public WireManager prefab;

    private CanvasGroup canvasGroup;
    private float currentTime;
    private bool isActive;

    private WireManager wireManager;

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        canvasGroup.alpha = 0f;

        timerSlider.maxValue = timerDuration;
        timerSlider.value = timerDuration;
        timerSlider.gameObject.SetActive(false);
    }

    private void Update()
    {
        /*
         if (Input.GetKeyDown(KeyCode.K) && !isActive)
        {

        IMPORTANT TO YOU REMCO: CALL THIS FUNCTION BELOW TO START THE MINIGAME, THE CODE IN IT IS JUST FOR TESTING PURPOSES!
        StartMinigame();
        }

        Thank you for the note, appreciate it!
        */

        if (isActive)
        {
            currentTime -= Time.deltaTime;
            timerSlider.value = currentTime;

            if (currentTime <= 0f) EndMinigame(false);
        }
    }

    protected override void OnShow(bool show)
    {
        if (show) StartMinigame();
    }

    private void StartMinigame()
    {
        if (wireManager) wireManager = null;
        wireManager = Instantiate(prefab, transform);
        wireManager.Completed += OnWiresCompleted;

        isActive = true;
        isMinigameGloballyActive = true;
        currentTime = timerDuration;
        timerSlider.gameObject.SetActive(true);
        StartCoroutine(FadeIn());
    }

    private void EndMinigame(bool success)
    {
        wireManager.Completed -= OnWiresCompleted;

        isActive = false;
        isMinigameGloballyActive = false;
        timerSlider.gameObject.SetActive(false);

        Destroy(wireManager.gameObject);

        StartCoroutine(FadeOut());

        Complete(success);
    }

    private void OnWiresCompleted()
    {
        EndMinigame(true);
    }

    private IEnumerator FadeIn()
    {
        float startAlpha = canvasGroup.alpha;
        var endAlpha = 1f;
        var time = 0f;

        while (time < fadeDuration)
        {
            time += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(startAlpha, endAlpha, time / fadeDuration);
            yield return null;
        }

        canvasGroup.alpha = endAlpha;
    }

    private IEnumerator FadeOut()
    {
        float startAlpha = canvasGroup.alpha;
        var endAlpha = 0f;
        var time = 0f;

        while (time < fadeDuration)
        {
            time += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(startAlpha, endAlpha, time / fadeDuration);
            yield return null;
        }

        canvasGroup.alpha = endAlpha;
    }
}