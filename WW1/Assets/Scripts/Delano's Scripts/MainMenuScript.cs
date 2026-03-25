using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private Button playButton;

    //switch the scenes when buttons are pressed, 0 meaning the original game and *1 resets the game for some reason(so i took advantage of it) and just 1 brings me back to the main menu
    public void PlayGame()
    {
        if (playButton) playButton.interactable = false;
        StartCoroutine(LoadGameplay());
    }

    private static IEnumerator LoadGameplay()
    {
        var op = SceneManager.LoadSceneAsync(1, LoadSceneMode.Single);
        while (!op.isDone) yield return null;
    }

    public void LeaveGame()
    {
        Application.Quit();
    }
}