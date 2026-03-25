using UnityEngine;

public class GameOverScript : MonoBehaviour

{
    public PlayerActions playerScript;
    public GameObject GameOverUI;
    public TargetBehaviour TargetBehaviour;
    public static bool IsOver = false;
    private void Update()
    {
        GameOver();
    }
    public void GameOver()
    {
        //when the player gets the kill the GameOverUi is active and the cursor is free to move to use the buttons (kill++ and int kill became buggy after adding assets)
        if (PlayerActions.kill == 1)
        {
            GameOverUI.SetActive(true);
            Time.timeScale = 0.0f;
            Cursor.lockState = CursorLockMode.None;
        }
        //when players health is 0 the GameOverUi pops up, meaning the player has died
        if (PlayerActions.health == 0)
        {
            GameOverUI.SetActive(true);
            Time.timeScale = 0.0f;
            Cursor.lockState = CursorLockMode.None;
        }
    }
}
