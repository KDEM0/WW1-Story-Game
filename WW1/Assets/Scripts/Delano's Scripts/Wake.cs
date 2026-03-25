using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Wake : MonoBehaviour
{
    public float fadeDuration = 2f;
    public Vector3 startRotation = new Vector3(70f, 10f, 30f);
    public Vector3 endRotation = new Vector3(20f, 50f, 60f);

    public static bool hasCameraControl = false;

    private CanvasGroup canvasGroup;
    public GameObject mainCamera;
    public Image eyes;
    public GameObject EYES;

    private void Awake()
    {
        eyes.enabled = true;
    }

    void Start()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        canvasGroup.alpha = 1f;
        if (canvasGroup == null)
        {
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }

        if (mainCamera != null)
        {
            mainCamera.transform.rotation = Quaternion.Euler(startRotation);
        }

        // Start the fade and camera transition
        StartCoroutine(FadeOutAndTransition());
    }

    private IEnumerator FadeOutAndTransition()
    {
        float elapsedTime = 0f;
        float startAlpha = canvasGroup.alpha;
        Quaternion startRot = mainCamera.transform.rotation;
        Quaternion endRot = Quaternion.Euler(endRotation);

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / fadeDuration;

            // Fade the panel
            canvasGroup.alpha = Mathf.Lerp(startAlpha, 0f, t);

            // Rotate the camera
            if (mainCamera != null)
            {
                mainCamera.transform.rotation = Quaternion.Lerp(startRot, endRot, t);
            }

            yield return null;
        }

        // Finalize
        canvasGroup.alpha = 0f;
        if (mainCamera != null)
        {
            mainCamera.transform.rotation = endRot;
        }

        Destroy(EYES);
    }
}
