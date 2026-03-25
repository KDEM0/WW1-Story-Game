using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class QuestSystem : MonoBehaviour
{
    [SerializeField]
    private TMP_Text objectives;
    [SerializeField]
    private List<string> quests = new List<string>();
    [SerializeField]
    private GameObject objA;
    [SerializeField]
    private GameObject objB;


    void Awake()
    {
        objectives = GetComponent<TMP_Text>();
        objectives.text = quests[0];
    }
}
