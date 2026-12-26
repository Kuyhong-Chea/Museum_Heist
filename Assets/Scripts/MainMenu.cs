using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    public int gameSceneIndex = 1;
    public Button playButton;
    public Button quitButton;

    void Start()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        playButton.onClick.AddListener(Play);
        quitButton.onClick.AddListener(Quit);
    }

    void Play()
    {
        SceneManager.LoadScene(gameSceneIndex);
    }

    void Quit()
    {
        Application.Quit();
    }
}
