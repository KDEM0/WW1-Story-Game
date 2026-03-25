using UnityEngine;

public class MenuScript : MonoBehaviour
{
    public static bool isPaused = false;
    public GameObject PauseMenuUI;

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            if (isPaused)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
    }

    void ResumeGame()
    {
        //PauseMenuUi is disabled and the game resumes
        PauseMenuUI.SetActive(false);
        isPaused = false;

        //if the game isn't paused timescale goes back to 1 (which is normal)
        if (isPaused == false)
        {
            Time.timeScale = 1.0f;
        }
    }

    void PauseGame()
    {
        //the PauseMenuUI is active and the game is paused
        PauseMenuUI.SetActive(true);
        isPaused = true;

        //if the game is paused the time goes to 0 (which freezes the game(still spawns the bullet when left click is pressed but despawns it instantly)
        if (isPaused == true)
        {
            Time.timeScale = 0.0f;
        }
        if (isPaused == true)
        {
            //unlocks the cursor so you can press the buttons
            Cursor.lockState = CursorLockMode.None;
        }
    }
}
