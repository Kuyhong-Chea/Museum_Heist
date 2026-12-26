using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("References")]
    public PlayerController player;
    public Transform playerSpawn;

    [Header("Rules")]
    public int maxCatches = 3;
    public float punchTime = 1.2f;
    public float punchHitTime = 1f;
    public float caughtScreenTime = 2.5f;
    public float respawnSafeTime = 2f;
    public float escapeTime = 30f;
    public string mainMenuScene = "MainMenu";

    public List<Artefact> stolenArtefacts = new List<Artefact>();

    [HideInInspector] public bool isGameOver = false;
    [HideInInspector] public bool isCaught = false;
    [HideInInspector] public bool isEscaping = false;

    // The guard who caught the player
    [HideInInspector] public GuardAI guard;

    GuardAI[] guards;
    bool isPunching;
    int totalArtefacts;
    int livesLeft;
    float safeTimer;
    float caughtTimer;
    float escapeTimer;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
    }

    void Start()
    {
        guards = FindObjectsByType<GuardAI>(FindObjectsSortMode.None);
        totalArtefacts = FindObjectsByType<Artefact>(FindObjectsSortMode.None).Length;
        livesLeft = maxCatches;

        HUD.Instance.UpdateLives(livesLeft);
        HUD.Instance.UpdateObjective("Find and steal the " + totalArtefacts + " artefacts. Each room has a riddle.");
        HUD.Instance.ShowMessage("Sneak in. Dodge the spinning red lasers and avoid the castle guards.", 5f);
    }

    void Update()
    {
        if (isCaught)
        {
            caughtTimer -= Time.unscaledDeltaTime;
            if (caughtTimer <= 0f)
            {
                if (isPunching)
                {
                    EndPunch();
                }
                else
                {
                    EndCaughtScreen();
                }
            }
            return;
        }

        if (safeTimer > 0f)
        {
            safeTimer -= Time.deltaTime;
        }

        if (isEscaping && !isGameOver)
        {
            CountDown();
        }

        if (!isGameOver && player.transform.position.y < -20f)
        {
            RespawnPlayer();
        }
    }

    public bool IsPlayerSafe()
    {
        return isCaught || safeTimer > 0f;
    }

    bool HasAllArtefacts()
    {
        return stolenArtefacts.Count >= totalArtefacts;
    }

    public void CollectArtefact(Artefact artefact)
    {
        stolenArtefacts.Add(artefact);
        SoundManager.Instance.PlayCollect();
        HUD.Instance.HideRiddle();

        string message = "SUCCESS! You found the " + artefact.artefactName + "!";

        if (HasAllArtefacts())
        {
            StartEscape();
        }
        else
        {
            HUD.Instance.ShowMessage(message + " (" + stolenArtefacts.Count + "/" + totalArtefacts + ")", 3f);
        }
    }

    // The final escape: both guards come, and the player must reach the exit in time
    void StartEscape()
    {
        isEscaping = true;
        escapeTimer = escapeTime;
        safeTimer = respawnSafeTime;

        foreach (GuardAI g in guards)
        {
            g.Alert(player.transform.position);
        }

        SoundManager.Instance.PlayAlarm();
        HUD.Instance.ShowMessage("You have all " + totalArtefacts + "! The guards are coming. Run to the exit!", 4f);
        HUD.Instance.UpdateObjective("Escape through the lobby exit before time runs out!");
    }

    void CountDown()
    {
        escapeTimer -= Time.deltaTime;
        HUD.Instance.UpdateTimer(escapeTimer);

        if (escapeTimer <= 0f)
        {
            EndGame(false, "Time ran out!\nYou didn't reach the exit. The heist has failed.");
        }
    }

    // Lasers and wrong items call this. Only the closest guard comes.
    public void AlertClosestGuard(Vector3 position)
    {
        GuardAI closestGuard = null;
        float closestDistance = Mathf.Infinity;

        foreach (GuardAI g in guards)
        {
            float distance = Vector3.Distance(g.transform.position, position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestGuard = g;
            }
        }

        closestGuard.Alert(position);
        SoundManager.Instance.PlayAlarm();
    }

    public void PlayerCaught(GuardAI catcher)
    {
        if (isGameOver || IsPlayerSafe()) return;

        isCaught = true;
        isPunching = true;
        caughtTimer = punchTime;
        HUD.Instance.HidePrompt();
        guard = catcher;
        guard.Punch();
        SoundManager.Instance.PlayPunch(punchHitTime);
    }

    void EndPunch()
    {
        isPunching = false;
        livesLeft--;
        HUD.Instance.UpdateLives(livesLeft);

        if (isEscaping)
        {
            isCaught = false;
            EndGame(false, "A castle guard caught you during the escape!\nThe heist has failed.");
        }
        else if (livesLeft <= 0)
        {
            isCaught = false;
            EndGame(false, "A castle guard caught you!\nYou were caught " + maxCatches + " times. The heist has failed.");
        }
        else
        {
            StartCaughtScreen();
        }
    }

    void StartCaughtScreen()
    {
        caughtTimer = caughtScreenTime;
        Time.timeScale = 0f;
        HUD.Instance.ShowCaughtScreen(livesLeft);
        SoundManager.Instance.PlayCaught();
    }

    void EndCaughtScreen()
    {
        isCaught = false;
        Time.timeScale = 1f;
        HUD.Instance.HideCaughtScreen();
        RespawnPlayer();
    }

    void RespawnPlayer()
    {
        player.Teleport(playerSpawn.position + Vector3.up * 0.05f, playerSpawn.rotation);
        safeTimer = respawnSafeTime;
        HUD.Instance.HideRiddle();
        foreach (GuardAI g in guards)
        {
            g.ResetGuard();
        }
    }

    public void TryExit()
    {
        if (isGameOver) return;

        if (HasAllArtefacts())
        {
            EndGame(true, "You escaped with all " + totalArtefacts + " artefacts.\nThe perfect heist!");
        }
        else
        {
            int missing = totalArtefacts - stolenArtefacts.Count;
            HUD.Instance.ShowMessage("You can't leave yet. Artefacts still to steal: " + missing, 3f);
        }
    }

    void EndGame(bool won, string text)
    {
        isGameOver = true;
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        HUD.Instance.ShowEndScreen(won, text);

        if (won)
        {
            SoundManager.Instance.PlayWin();
        }
        else
        {
            SoundManager.Instance.PlayLose();
        }
    }

    public void PlayAgain()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GoToMainMenu()
    {
        if (Application.CanStreamedLevelBeLoaded(mainMenuScene))
        {
            SceneManager.LoadScene(mainMenuScene);
        }
        else
        {
            Debug.LogWarning("MainMenu scene is not in Build Settings. Run Museum > Create Main Menu Scene.");
            PlayAgain();
        }
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
