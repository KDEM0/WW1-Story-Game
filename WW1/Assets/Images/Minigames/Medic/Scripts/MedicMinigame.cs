using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class MedicMinigame : MonoBehaviour
{
    public Button tweezersButton;
    public Button alcoholButton;
    public Button ragButton;
    public Button bandageButton;

    public Slider[] glassSliders; // 4 sliders

    public GameObject[] glassShardObjects; // 4 shard sprites

    public RectTransform[] shardRects; // 4 shard UI rects (same order as sliders)

    public Vector2[] pullOffsets; // how far each shard moves when slider goes 0->1 (per shard)

    public GameObject dirtyArmObject;

    public Slider cleanProgressBar; // side bar showing cleaning progress (0�1)

    public GameObject bandagedArmSprite; // final bandaged arm sprite (BandagedArm.png)

    public RectTransform armArea; // RectTransform of the arm image (target area)

    public RectTransform alcoholIcon;

    public RectTransform ragIcon;
    public RectTransform bandageIcon;

    //gets the timer so when game is finished you get an ending
    public MinigameTimer timer; // drag the MinigameTimer component here

    private float cleanSpeed = 0.5f; // how fast the rag cleans (0�1 per second)
    private RectTransform activeDragIcon;
    private Vector3 alcoholStartPos, ragStartPos, bandageStartPos;
    private bool armClean;
    private bool canBandage;
    private float cleanProgress;
    private Tool currentTool = Tool.None;
    private Image[] dirtyArmImages;

    private int glassShardsRemoved;
    private bool hasAlcohol;

    private bool isDragging;

    private bool[] shardDone;
    private Vector2[] shardStartPos;

    private void Start()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.Confined;

        dirtyArmImages = dirtyArmObject.GetComponentsInChildren<Image>();
        // Initial button states
        tweezersButton.interactable = true;
        alcoholButton.interactable = false;
        ragButton.interactable = false;
        bandageButton.interactable = false;

        // Save start positions of draggable icons
        alcoholStartPos = alcoholIcon.position;
        ragStartPos = ragIcon.position;
        bandageStartPos = bandageIcon.position;

        bandagedArmSprite.SetActive(false);
        cleanProgressBar.value = 0f;

        shardDone = new bool[glassSliders.Length];

        shardStartPos = new Vector2[shardRects.Length];
        for (var i = 0; i < shardRects.Length; i++) shardStartPos[i] = shardRects[i].anchoredPosition;


        // Sliders disabled until tweezers used
        foreach (var s in glassSliders) s.interactable = false;

        // Hook up slider listeners
        for (var i = 0; i < glassSliders.Length; i++)
        {
            var idx = i;
            glassSliders[i].onValueChanged.AddListener(value => OnGlassSliderChanged(idx, value));
        }

        // Hook up button listeners
        tweezersButton.onClick.AddListener(OnTweezersPressed);
        alcoholButton.onClick.AddListener(OnAlcoholPressed);
        ragButton.onClick.AddListener(OnRagPressed);
        bandageButton.onClick.AddListener(OnBandagePressed);
    }

    private void Update()
    {
        // Handle dragging visuals
        if (isDragging && activeDragIcon != null)
        {
            activeDragIcon.position = Input.mousePosition;

            // When mouse released, check where dropped
            // Click-to-drop
            if (Input.GetMouseButtonDown(0))
            {
                var droppedOnArm = IsMouseOverArm();

                if (droppedOnArm)
                    switch (currentTool)
                    {
                        case Tool.Alcohol:
                            hasAlcohol = true;
                            ragButton.interactable = true;
                            // optional: hide alcohol icon after use
                            // alcoholIcon.gameObject.SetActive(false);
                            break;

                        case Tool.Bandage:
                            if (canBandage)
                                ApplyBandage();
                            break;
                    }

                StopDragging();
            }
        }

        // Special case: cleaning happens while dragging rag
        if (isDragging && currentTool == Tool.Rag) HandleCleaningWhileDragging();
    }

    // ---------- GLASS / TWEEZERS ----------

    private void OnTweezersPressed()
    {
        // Enable sliders so player can remove shards
        foreach (var s in glassSliders) s.interactable = true;
    }

    private void OnGlassSliderChanged(int index, float value)
    {
        if (shardDone[index]) return;

        if (value >= 1f)
        {
            shardDone[index] = true;

            // Let shard fall
            if (glassShardObjects[index].GetComponent<Rigidbody2D>() == null)
                glassShardObjects[index].AddComponent<Rigidbody2D>();

            glassSliders[index].interactable = false;
            glassShardsRemoved++;

            if (glassShardsRemoved >= glassShardObjects.Length)
                // All shards removed, enable alcohol
                alcoholButton.interactable = true;
        }

        IEnumerator FallOffUI(RectTransform shard)
        {
            var t = 0f;
            var start = shard.anchoredPosition;
            var end = start + new Vector2(0f, -300f); // how far it falls down

            // Optional fade if it has an Image:
            var img = shard.GetComponent<Image>();
            var startColor = img ? img.color : Color.white;

            while (t < 1f)
            {
                t += Time.deltaTime * 2f; // fall speed
                shard.anchoredPosition = Vector2.Lerp(start, end, t);

                if (img)
                {
                    var c = startColor;
                    c.a = Mathf.Lerp(startColor.a, 0f, t);
                    img.color = c;
                }

                yield return null;
            }

            shard.gameObject.SetActive(false);
        }


        void OnGlassSliderChanged(int index, float value)
        {
            if (shardDone[index]) return;

            // Move the shard as the slider increases (looks like pulling it out)
            shardRects[index].anchoredPosition =
                shardStartPos[index] + pullOffsets[index] * value;

            if (value >= 1f)
            {
                shardDone[index] = true;

                glassSliders[index].interactable = false;
                glassShardsRemoved++;

                // UI "fall off" effect
                StartCoroutine(FallOffUI(shardRects[index]));

                if (glassShardsRemoved >= glassShardObjects.Length) alcoholButton.interactable = true;
            }
        }
    }

    // ---------- ALCOHOL ----------

    private void OnAlcoholPressed()
    {
        if (!alcoholButton.interactable) return;

        currentTool = Tool.Alcohol;
        StartDragging(alcoholIcon);
    }

    // ---------- RAG / CLEANING ----------

    private void OnRagPressed()
    {
        if (!ragButton.interactable || !hasAlcohol) return;

        currentTool = Tool.Rag;
        StartDragging(ragIcon);
    }

    private void HandleCleaningWhileDragging()
    {
        // While holding mouse and rag over the arm, increase clean progress
        if (currentTool != Tool.Rag) return;


        if (IsMouseOverArm())
        {
            cleanProgress += cleanSpeed * Time.deltaTime;
            cleanProgress = Mathf.Clamp01(cleanProgress);

            var alpha = 1f - cleanProgress;
            foreach (var img in dirtyArmImages)
            {
                var c = img.color;
                c.a = alpha;
                img.color = c;
            }

            cleanProgressBar.value = cleanProgress;

            if (!armClean && cleanProgress >= 1f)
            {
                armClean = true;
                canBandage = true;
                bandageButton.interactable = true;
            }

            if (!armClean && cleanProgress >= 1f)
            {
                armClean = true;
                canBandage = true;
                bandageButton.interactable = true;

                dirtyArmObject.SetActive(false); // optional
            }
        }
    }

    // ---------- BANDAGE ----------

    private void OnBandagePressed()
    {
        if (!canBandage) return;

        currentTool = Tool.Bandage;
        StartDragging(bandageIcon);
    }

    private void ApplyBandage()
    {
        bandagedArmSprite.SetActive(true);
        // you can hide the dirty/clean arm sprite here if you want
        // dirtyArmImage.gameObject.SetActive(false);

        if (timer != null) timer.MarkMinigameFinished(); // tells timer script we�re done (success)
    }

    //DRAGGING LOGIC

    private void StartDragging(RectTransform icon)
    {
        activeDragIcon = icon;
        isDragging = true;
    }

    private void StopDragging()
    {
        isDragging = false;
        currentTool = Tool.None;

        // Snap icons back to original positions
        alcoholIcon.position = alcoholStartPos;
        ragIcon.position = ragStartPos;
        bandageIcon.position = bandageStartPos;

        activeDragIcon = null;
    }

    private bool IsMouseOverArm()
    {
        return RectTransformUtility.RectangleContainsScreenPoint(
            armArea,
            Input.mousePosition,
            null);
    }

    private enum Tool
    {
        None,
        Alcohol,
        Rag,
        Bandage
    }
}