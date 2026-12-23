using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Esc pauses the game and shows Resume, Main Menu and Quit.
public class PauseMenu : MonoBehaviour
{
    public GameObject pausePanel;
    public Button resumeButton;
    public Button mainMenuButton;
    public Button quitButton;

    bool isPaused = false;

    void Start()
    {
        pausePanel.SetActive(false);

        // Choose what each button does when it is clicked
        resumeButton.onClick.AddListener(Resume);
        mainMenuButton.onClick.AddListener(GameManager.Instance.GoToMainMenu);
        quitButton.onClick.AddListener(GameManager.Instance.QuitGame);
    }

    void Update()
    {
        if (GameManager.Instance.isGameOver || GameManager.Instance.isCaught) return;

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (isPaused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }
    }

    void Pause()
    {
        isPaused = true;
        Time.timeScale = 0f;                       // freeze the game
        pausePanel.SetActive(true);
        Cursor.lockState = CursorLockMode.None;    // free the mouse
        Cursor.visible = true;
    }

    void Resume()
    {
        isPaused = false;
        Time.timeScale = 1f;                       // normal speed again
        pausePanel.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;  // the mouse looks around again
        Cursor.visible = false;
    }
}
