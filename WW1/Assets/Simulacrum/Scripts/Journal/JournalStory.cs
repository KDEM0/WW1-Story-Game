using System.Collections.Generic;
using Simulacrum.Data;
using Simulacrum.Scripts.Managers;
using Simulacrum.Scripts.Registries;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class JournalStory : MonoBehaviour
{
    [SerializeField] private JournalLayout layout;

    [SerializeField] private TextMeshProUGUI headerLeft;
    [SerializeField] private TextMeshProUGUI bodyLeft;
    [SerializeField] private TextMeshProUGUI headerRight;
    [SerializeField] private TextMeshProUGUI bodyRight;

    [SerializeField] private Button previousButton;
    [SerializeField] private Button nextButton;

    [SerializeField] private string lockedHeader = "???";
    [SerializeField] private string lockedBody = "";

    private readonly HashSet<StoryID> _collected = new();

    private int _currentSpread;
    private int _maxUnlockedSpread;

    private StoryRegistry _storyRegistry;

    private void Awake()
    {
        _storyRegistry = Registries.Story;

        previousButton.onClick.AddListener(() => SetSpread(_currentSpread - 1));
        nextButton.onClick.AddListener(() => SetSpread(_currentSpread + 1));

        RecalcMaxUnlockedSpread();
        RefreshPage();
    }

    public void UnlockStory(StoryID id, bool toast = true)
    {
        if (!_collected.Add(id)) return;

        RecalcMaxUnlockedSpread();

        RefreshPage();

        if (toast) Managers.Canvas.StoryToast.Show("Journal bijgewerkt");
    }

    private void SetSpread(int spread)
    {
        _currentSpread = Mathf.Clamp(spread, 0, _maxUnlockedSpread);
        RefreshPage();
    }

    private void RecalcMaxUnlockedSpread()
    {
        _maxUnlockedSpread = 0;

        if (layout == null || layout.spreads == null || layout.spreads.Count == 0)
            return;

        int last = -1;
        for (var i = 0; i < layout.spreads.Count; i++)
        {
            JournalSpread s = layout.spreads[i];
            bool anyUnlocked =
                (s.left != StoryID.None && _collected.Contains(s.left)) ||
                (s.right != StoryID.None && _collected.Contains(s.right));

            if (anyUnlocked) last = i;
        }

        _maxUnlockedSpread = Mathf.Max(0, last);
        _currentSpread = Mathf.Clamp(_currentSpread, 0, _maxUnlockedSpread);
    }

    private void RefreshPage()
    {
        if (layout == null || layout.spreads == null || layout.spreads.Count == 0)
        {
            ClearAll();
            previousButton.interactable = false;
            nextButton.interactable = false;
            return;
        }

        JournalSpread spread = layout.spreads[_currentSpread];

        ApplyZone(spread.left, headerLeft, bodyLeft);
        ApplyZone(spread.right, headerRight, bodyRight);

        previousButton.interactable = _currentSpread > 0;
        nextButton.interactable = _currentSpread < _maxUnlockedSpread;
    }

    private void ApplyZone(StoryID id, TextMeshProUGUI header, TextMeshProUGUI body)
    {
        if (id == StoryID.None)
        {
            header.text = "";
            body.text = "";
            return;
        }

        if (!_collected.Contains(id))
        {
            header.text = lockedHeader;
            body.text = lockedBody;
            return;
        }

        if (_storyRegistry != null && _storyRegistry.TryGetStory(id, out StoryEntry entry) && entry != null)
        {
            // Adjust field names to your StoryEntry
            header.text = entry.keyword;
            body.text = entry.text;
        }
        else
        {
            header.text = $"[Missing: {id}]";
            body.text = "";
        }
    }

    private void ClearAll()
    {
        headerLeft.text = bodyLeft.text = headerRight.text = bodyRight.text = "";
    }
}