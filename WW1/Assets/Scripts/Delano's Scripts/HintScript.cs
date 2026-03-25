using System.Collections;
using TMPro;
using UnityEngine;

// HintScript; This script shows text on the screen for a brief moment. It tells the player the use of the compass in-game so that they know where to go next

// Script UNUSED for final product
public class HintScript : MonoBehaviour
{
    public TMP_Text textComponent;
    public float displayTime = 10f;
    public float fadeDuration = 1f;


    void Start()
    {
        ShowText("Dit kompas is eigenlijk best handig. Misschien moet ik maar de RODE pijl volgen, wil ik meer te weten komen over dit gebied...");
    }

    // Actually shows the text on the screen
    public void ShowText(string message)
    {
        textComponent.text = message;
        textComponent.alpha = 1f;
        StartCoroutine(FadeOut());
    }

    // Fades out the text after a few seconds
    private IEnumerator FadeOut()
    {
        yield return new WaitForSeconds(displayTime);
        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            textComponent.alpha = Mathf.Lerp(1f, 0f, elapsed / fadeDuration);
            yield return null;
        }
        textComponent.alpha = 0f;
    }
}
