using System.Collections;
using UnityEngine;

public class SpotlightManager : MonoBehaviour
{
    public static SpotlightManager Instance { get; private set; }

    public GameObject sl1;
    public GameObject sl2;
    public GameObject sl3;

    private enum SpotlightState
    {
        None,
        First,
        Second,
        Third
    }

    private SpotlightState currentState = SpotlightState.None;
    private bool thirdSpotlightUsed = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    void Start()
    {
        StartCoroutine(StartFirstSpotlight());
    }

    void Update()
    {
        HandleInput();
    }

    private IEnumerator StartFirstSpotlight()
    {
        yield return new WaitForSecondsRealtime(2f);

        sl1.SetActive(true);
        Time.timeScale = 0f;
        currentState = SpotlightState.First;
    }

    private void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            switch (currentState)
            {
                case SpotlightState.First:
                    sl1.SetActive(false);
                    ShowSecondSpotlight();
                    break;

                case SpotlightState.Second:
                    sl2.SetActive(false);
                    Time.timeScale = 1f;
                    currentState = SpotlightState.None;
                    break;

                case SpotlightState.Third:
                    sl3.SetActive(false);
                    Time.timeScale = 1f;
                    currentState = SpotlightState.None;
                    break;
            }
        }

        if (Input.GetKeyDown(KeyCode.Tab) &&
            currentState == SpotlightState.None &&
            !thirdSpotlightUsed)
        {
            ShowThirdSpotlight();
        }
    }

    private void ShowSecondSpotlight()
    {
        sl2.SetActive(true);
        currentState = SpotlightState.Second;
    }

    private void ShowThirdSpotlight()
    {
        sl3.SetActive(true);
        Time.timeScale = 0f;
        currentState = SpotlightState.Third;
        thirdSpotlightUsed = true;
    }

    public void SpotLight2()
    {
        if (currentState != SpotlightState.None) return;

        sl2.SetActive(true);
        Time.timeScale = 0f;
        currentState = SpotlightState.Second;
    }
}
