using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Teleporter : MonoBehaviour
{
    public GameObject destination;
    public Image fadePanel;
    public float fadeDuration = 1f;
    public float teleportDelay = 0.5f;

    private bool isTeleporting = false;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !isTeleporting)
        {
            Debug.Log("Hit");
            isTeleporting = true;
            StartCoroutine(TeleportSequence(other.gameObject));
        }
    }

    private IEnumerator TeleportSequence(GameObject player)
    {
        yield return StartCoroutine(Fade(1f));

        yield return new WaitForSeconds(teleportDelay);

        if (destination != null)
        {
            player.transform.position = destination.transform.position;
        }

        yield return StartCoroutine(Fade(0f));

        isTeleporting = false;
    }

    private IEnumerator Fade(float targetAlpha)
    {
        float startAlpha = fadePanel.color.a;
        float elapsedTime = 0f;

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            float newAlpha = Mathf.Lerp(startAlpha, targetAlpha, elapsedTime / fadeDuration);
            fadePanel.color = new Color(fadePanel.color.r, fadePanel.color.g, fadePanel.color.b, newAlpha);
            yield return null;
        }

        fadePanel.color = new Color(fadePanel.color.r, fadePanel.color.g, fadePanel.color.b, targetAlpha);
    }
}
