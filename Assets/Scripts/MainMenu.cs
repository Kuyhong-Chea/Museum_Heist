using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// The title screen: Play, How to Play and Quit.
public class MainMenu : MonoBehaviour
{
    public int gameSceneIndex = 1;   // the museum scene's number in Build Settings
    public Button playButton;
    public Button howToPlayButton;
    public Button quitButton;
    public GameObject howToPlayPanel;
    public Button closeHowToPlayButton;

    void Start()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;   // free the mouse so the player can click buttons
        Cursor.visible = true;
        howToPlayPanel.SetActive(false);

        // Choose what each button does when it is clicked
        playButton.onClick.AddListener(Play);
        howToPlayButton.onClick.AddListener(OpenHowToPlay);
        closeHowToPlayButton.onClick.AddListener(CloseHowToPlay);
        quitButton.onClick.AddListener(Quit);
    }

    void Play()
    {
        SceneManager.LoadScene(gameSceneIndex);
    }

    void OpenHowToPlay()
    {
        howToPlayPanel.SetActive(true);
    }

    void CloseHowToPlay()
    {
        howToPlayPanel.SetActive(false);
    }

    void Quit()
    {
        Application.Quit();   // only works in the finished build, not inside the Unity editor
    }
}
