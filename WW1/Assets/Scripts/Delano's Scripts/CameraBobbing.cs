using UnityEngine;

// Script for camera bobbing while the player moves around. Specifically when holding or pressing WASD to move

// Script USED for the final product
public class CameraBobbing : MonoBehaviour
{
    public float bobbingSpeed = 10f;
    public float bobbingAmount = 0.05f;
    public float midpoint = 0f;

    public float stopLerpSpeed = 5f;

    private float timer = 0f;
    private Vector3 originalPosition;
    private float currentBobbingOffset = 0f;

    void Start()
    {
        originalPosition = transform.localPosition;
    }

    // Constantly checks if other UI elements are in play so that the bobbing gets disabled if the user has other UI elements open
    // Otherwise, bob the camera
    void Update()
    {
        if (!MinigamePanel.isMinigameGloballyActive && !JournalScript.isPaused)
        {
            float horizontal = Input.GetAxis("Horizontal");
            float vertical = Input.GetAxis("Vertical");

            if (Mathf.Abs(horizontal) > 0.1f || Mathf.Abs(vertical) > 0.1f)
            {
                timer += Time.deltaTime * bobbingSpeed;

                float targetBobbingOffset = Mathf.Sin(timer) * bobbingAmount;

                currentBobbingOffset = Mathf.Lerp(currentBobbingOffset, targetBobbingOffset, Time.deltaTime * bobbingSpeed);
            }
            else
            {
                currentBobbingOffset = Mathf.Lerp(currentBobbingOffset, 0f, Time.deltaTime * stopLerpSpeed);

                if (Mathf.Abs(currentBobbingOffset) < 0.001f)
                {
                    timer = 0f;
                    currentBobbingOffset = 0f;
                }
            }

            transform.localPosition = new Vector3(
                originalPosition.x,
                originalPosition.y + currentBobbingOffset,
                originalPosition.z
            );
        }
    }
}
