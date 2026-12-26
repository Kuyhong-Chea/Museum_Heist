using UnityEngine;
using UnityEngine.UI;

public class HUD : MonoBehaviour
{
    public static HUD Instance;

    [Header("Always on screen")]
    public Text livesText;
    public Text objectiveText;
    public Text promptText;
    public Text messageText;
    public Text hiddenText;
    public Text timerText;
    public Image staminaBar;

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
        timerText.text = "";
    }

    void Start()
    {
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

        UpdateStaminaBar();

        if (messageTimer > 0f)
        {
            messageTimer -= Time.unscaledDeltaTime;
            if (messageTimer <= 0f)
            {
                messageText.text = "";
            }
        }
    }

    void UpdateStaminaBar()
    {
        PlayerController player = GameManager.Instance.player;

        float amount = player.stamina / player.maxStamina;
        staminaBar.transform.localScale = new Vector3(amount, 1f, 1f);

        if (player.isTired)
        {
            staminaBar.color = new Color(1f, 0.3f, 0.3f);
        }
        else
        {
            staminaBar.color = new Color(1f, 0.82f, 0.3f);
        }
    }

    public void UpdateLives(int lives)
    {
        livesText.text = "Lives: " + lives;
    }

    public void UpdateTimer(float seconds)
    {
        timerText.text = Mathf.CeilToInt(seconds).ToString();
    }

    public void UpdateObjective(string text)
    {
        objectiveText.text = text;
    }

    public void ShowMessage(string text, float seconds)
    {
        messageText.text = text;
        messageTimer = seconds;
    }

    public void ShowPrompt(string text, Vector3 screenPosition)
    {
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
            endTitleText.color = new Color(1f, 0.82f, 0.3f);
        }
        else
        {
            endTitleText.text = "BUSTED";
            endTitleText.color = new Color(1f, 0.3f, 0.3f);
        }

        endBodyText.text = text;
        endPanel.SetActive(true);
    }
}
