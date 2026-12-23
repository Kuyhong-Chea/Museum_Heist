using UnityEngine;
using UnityEngine.UI;

// Everything drawn on the screen during the game. Other scripts call these methods to show things.
public class HUD : MonoBehaviour
{
    // Lets any script use the HUD by writing HUD.Instance
    public static HUD Instance;

    [Header("Always on screen")]
    public Text livesText;
    public Text objectiveText;
    public Text promptText;
    public Text messageText;
    public Text hiddenText;      // shows "HIDDEN" while the player is hiding

    [Header("Riddle box")]
    public GameObject riddlePanel;
    public Text riddleTitleText;
    public Text riddleBodyText;

    [Header("Caught screen")]
    public GameObject caughtPanel;
    public Text caughtBodyText;

    [Header("Win / lose screen")]
    public GameObject endPanel;
    public Text endTitleText;
    public Text endBodyText;
    public Button playAgainButton;
    public Button endMenuButton;

    float messageTimer;

    void Awake()
    {
        Instance = this;
        riddlePanel.SetActive(false);
        caughtPanel.SetActive(false);
        endPanel.SetActive(false);
        promptText.text = "";
        messageText.text = "";
    }

    void Start()
    {
        // Choose what each button does when it is clicked
        playAgainButton.onClick.AddListener(GameManager.Instance.PlayAgain);
        endMenuButton.onClick.AddListener(GameManager.Instance.GoToMainMenu);
    }

    void Update()
    {
        if (GameManager.Instance.player.IsHidden())
        {
            hiddenText.text = "HIDDEN";
        }
        else
        {
            hiddenText.text = "";
        }

        // Clear the message when its time runs out
        // (unscaledDeltaTime keeps counting even when the game is frozen)
        if (messageTimer > 0f)
        {
            messageTimer -= Time.unscaledDeltaTime;
            if (messageTimer <= 0f)
            {
                messageText.text = "";
            }
        }
    }

    public void UpdateLives(int lives)
    {
        livesText.text = "Lives: " + lives;
    }

    public void UpdateObjective(string text)
    {
        objectiveText.text = text;
    }

    // Shows a message for a number of seconds
    public void ShowMessage(string text, float seconds)
    {
        messageText.text = text;
        messageTimer = seconds;
    }

    // Shows "Press E to collect" at a place on the screen
    public void ShowPrompt(string text, Vector3 screenPosition)
    {
        // Clamp keeps it on the screen, and below the riddle box
        screenPosition.x = Mathf.Clamp(screenPosition.x, Screen.width * 0.1f, Screen.width * 0.9f);
        screenPosition.y = Mathf.Clamp(screenPosition.y, Screen.height * 0.15f, Screen.height * 0.75f);
        screenPosition.z = 0f;

        promptText.text = text;
        promptText.transform.position = screenPosition;
    }

    public void HidePrompt()
    {
        promptText.text = "";
    }

    public void ShowRiddle(string room, string riddle)
    {
        riddleTitleText.text = room;
        riddleBodyText.text = riddle;
        riddlePanel.SetActive(true);
    }

    public void HideRiddle()
    {
        riddlePanel.SetActive(false);
    }

    // Shows "YOU'VE BEEN CAUGHT" over the whole screen
    public void ShowCaughtScreen(int lives)
    {
        HidePrompt();
        HideRiddle();
        messageText.text = "";
        caughtBodyText.text = "Back to the entrance.\nLives left: " + lives;
        caughtPanel.SetActive(true);
    }

    public void HideCaughtScreen()
    {
        caughtPanel.SetActive(false);
    }

    public void ShowEndScreen(bool won, string text)
    {
        HidePrompt();
        HideRiddle();

        if (won)
        {
            endTitleText.text = "HEIST COMPLETE";
            endTitleText.color = new Color(1f, 0.82f, 0.3f);   // gold
        }
        else
        {
            endTitleText.text = "BUSTED";
            endTitleText.color = new Color(1f, 0.3f, 0.3f);    // red
        }

        endBodyText.text = text;
        endPanel.SetActive(true);
    }
}
