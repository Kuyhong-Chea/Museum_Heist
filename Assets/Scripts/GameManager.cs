using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// The rules of the game: collecting artefacts, losing lives, winning and losing.
public class GameManager : MonoBehaviour
{
    // Lets any script use the GameManager by writing GameManager.Instance
    public static GameManager Instance;

    [Header("References")]
    public PlayerController player;
    public Transform playerSpawn;         // the museum entrance

    [Header("Rules")]
    public int maxCatches = 3;
    public float punchTime = 1.2f;        // seconds from the start of the guard's punch until the caught screen
    public float caughtScreenTime = 2.5f; // how long "YOU'VE BEEN CAUGHT" stays on the screen (seconds)
    public float respawnSafeTime = 2f;    // seconds after respawning when nothing can catch you
    public string mainMenuScene = "MainMenu";

    public List<Artefact> stolenArtefacts = new List<Artefact>();   // the player's inventory

    [HideInInspector] public bool isGameOver = false;
    [HideInInspector] public bool isCaught = false;   // true during the punch and the caught screen

    [HideInInspector] public GuardAI guard;

    bool isPunching;
    int totalArtefacts;
    int livesLeft;
    float safeTimer;
    float caughtTimer;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;   // 1 = normal speed, 0 = frozen
    }

    void Start()
    {
        guard = FindFirstObjectByType<GuardAI>();
        totalArtefacts = FindObjectsByType<Artefact>(FindObjectsSortMode.None).Length;
        livesLeft = maxCatches;

        HUD.Instance.UpdateLives(livesLeft);
        HUD.Instance.UpdateObjective("Find and steal the " + totalArtefacts + " artefacts. Each room has a riddle.");
        HUD.Instance.ShowMessage("Sneak in. Dodge the spinning red lasers and avoid the castle guard.", 5f);
    }

    void Update()
    {
        // Caught: first the guard punches, then the caught screen shows, then back to the entrance
        // (unscaledDeltaTime keeps counting even when the game is frozen)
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

        // If the player ever falls out of the map, put them back (no life lost)
        if (!isGameOver && player.transform.position.y < -20f)
        {
            RespawnPlayer();
        }
    }

    // True while the player is being caught, and for 2 seconds after respawning
    public bool IsPlayerSafe()
    {
        return isCaught || safeTimer > 0f;
    }

    bool HasAllArtefacts()
    {
        return stolenArtefacts.Count >= totalArtefacts;
    }

    // Called by an Artefact when the player takes it
    public void CollectArtefact(Artefact artefact)
    {
        stolenArtefacts.Add(artefact);
        HUD.Instance.HideRiddle();

        string message = "SUCCESS! You found the " + artefact.artefactName + "!";

        if (HasAllArtefacts())
        {
            HUD.Instance.ShowMessage(message + " That's all " + totalArtefacts + ". Now escape!", 4f);
            HUD.Instance.UpdateObjective("Escape through the lobby exit!");
        }
        else
        {
            HUD.Instance.ShowMessage(message + " (" + stolenArtefacts.Count + "/" + totalArtefacts + ")", 3f);
        }
    }

    // Called by the guard when he catches the player
    public void PlayerCaught()
    {
        if (isGameOver || IsPlayerSafe()) return;

        isCaught = true;       // the player can't move now, and looks at the guard
        isPunching = true;
        caughtTimer = punchTime;
        HUD.Instance.HidePrompt();
        guard.Punch();
    }

    // The punch has landed: take a life
    void EndPunch()
    {
        isPunching = false;
        livesLeft--;
        HUD.Instance.UpdateLives(livesLeft);

        if (livesLeft <= 0)
        {
            isCaught = false;
            EndGame(false, "The castle guard caught you!\nYou were caught " + maxCatches + " times. The heist has failed.");
        }
        else
        {
            StartCaughtScreen();
        }
    }

    void StartCaughtScreen()
    {
        caughtTimer = caughtScreenTime;
        Time.timeScale = 0f;   // freeze the game
        HUD.Instance.ShowCaughtScreen(livesLeft);
    }

    void EndCaughtScreen()
    {
        isCaught = false;
        Time.timeScale = 1f;   // normal speed again
        HUD.Instance.HideCaughtScreen();
        RespawnPlayer();
    }

    void RespawnPlayer()
    {
        player.Teleport(playerSpawn.position + Vector3.up * 0.05f, playerSpawn.rotation);
        safeTimer = respawnSafeTime;
        HUD.Instance.HideRiddle();
        guard.ResetGuard();
    }

    // Called by the ExitDoor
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
        Time.timeScale = 0f;                       // freeze the game
        Cursor.lockState = CursorLockMode.None;    // free the mouse so the player can click buttons
        Cursor.visible = true;
        HUD.Instance.ShowEndScreen(won, text);
    }

    // ---------- Buttons ----------

    public void PlayAgain()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);   // load this scene again
    }

    public void GoToMainMenu()
    {
        // The menu can only open if it is in Build Settings (Museum > Create Main Menu Scene adds it)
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
        Application.Quit();   // only works in the finished build, not inside the Unity editor
    }
}
