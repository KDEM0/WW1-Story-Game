using UnityEngine;
using UnityEngine.EventSystems;

public class Wires : MonoBehaviour, IDragHandler, IEndDragHandler
{
    public RectTransform correctTarget;
    public RectTransform startPoint;
    public RectTransform wireImage;
    public float snapDistance = 40f;
    private Canvas canvas;
    private bool isConnected;

    private RectTransform plug;
    private Vector2 startPlugPos;

    private WireManager wireManager;

    private void Awake()
    {
        plug = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
        wireManager = GetComponentInParent<WireManager>();
    }

    private void Start()
    {
        startPlugPos = plug.anchoredPosition;
        UpdateWire();
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (isConnected) return;

        plug.anchoredPosition += eventData.delta / canvas.scaleFactor;
        UpdateWire();
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (isConnected) return;

        if (Vector2.Distance(plug.position, correctTarget.position) < snapDistance)
        {
            plug.position = correctTarget.position;
            isConnected = true;
        }
        else
        {
            plug.anchoredPosition = startPlugPos;
        }

        UpdateWire();

        if (isConnected)
            wireManager.WireConnected();
    }

    private void UpdateWire()
    {
        Vector2 start = startPoint.position;
        Vector2 end = plug.position;

        Vector2 direction = end - start;
        float distance = direction.magnitude;

        wireImage.position = start + direction / 2f;
        wireImage.sizeDelta = new Vector2(distance, wireImage.sizeDelta.y);

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        wireImage.rotation = Quaternion.Euler(0, 0, angle);
    }
}