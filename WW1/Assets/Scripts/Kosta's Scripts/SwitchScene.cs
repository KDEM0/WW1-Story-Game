using UnityEngine;
using UnityEngine.SceneManagement;

public class SwitchToMainMenu : MonoBehaviour
{
    float t;

    void Update()
    {
        t += Time.deltaTime;
        if (t >= 60f || Input.GetKeyDown(KeyCode.Space))
            SceneManager.LoadScene("MainMenu");
    }
}
