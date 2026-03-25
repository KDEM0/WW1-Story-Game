using UnityEngine;

// Footstep script; produces footstep sounds when the player moves around when pressing or holding WASD and stops if the player stops as well by releasing those keys

// Script USED for final product

public class FootstepController : MonoBehaviour
{
    public AudioClip[] footstepSounds;
    public float stepInterval = 0.62f;
    public float volume = 0.5f;

    private AudioSource audioSource;
    private float stepTimer = 0f;
    private bool wasMoving = false;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        bool isMoving = Mathf.Abs(horizontal) > 0.1f || Mathf.Abs(vertical) > 0.1f;

        // Constantly checks if the player is moving or does NOT have UI elements open, so that the footstep sounds do not play when the player interacts with those elements.
        // Otherwise, play the footstep sounds
        if (isMoving && !MinigamePanel.isMinigameGloballyActive && !JournalScript.isPaused)
        {
            if (!wasMoving)
            {
                PlayFootstep();
                stepTimer = 0f;
            }
            else
            {
                stepTimer += Time.deltaTime;
                if (stepTimer >= stepInterval)
                {
                    PlayFootstep();
                    stepTimer = 0f;
                }
            }
        }
        else
        {
            stepTimer = 0f;
        }

        wasMoving = isMoving;
    }

    // Function that actually plays the footstep sounds
    void PlayFootstep()
    {
        if (footstepSounds.Length > 0 && audioSource != null)
        {
            AudioClip clip = footstepSounds[Random.Range(0, footstepSounds.Length)];
            audioSource.PlayOneShot(clip, volume);
        }
    }
}
