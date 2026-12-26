using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    public AudioSource backgroundMusic;
    public AudioSource chaseMusic;
    public AudioSource alarm;
    public AudioSource collect;
    public AudioSource punch;
    public AudioSource caught;
    public AudioSource win;
    public AudioSource lose;

    GuardAI[] guards;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        guards = FindObjectsByType<GuardAI>(FindObjectsSortMode.None);
    }

    void Update()
    {
        if (GameManager.Instance.isCaught)
        {
            alarm.Stop();
        }

        // The game is frozen when paused, on the caught screen and at the end
        if (Time.timeScale == 0f)
        {
            backgroundMusic.Pause();
            chaseMusic.Pause();
            alarm.Pause();
            return;
        }

        alarm.UnPause();

        if (IsAnyGuardChasing() || GameManager.Instance.isEscaping)
        {
            backgroundMusic.Pause();
            if (!chaseMusic.isPlaying) chaseMusic.Play();
        }
        else
        {
            chaseMusic.Stop();
            if (!backgroundMusic.isPlaying) backgroundMusic.Play();
        }
    }

    bool IsAnyGuardChasing()
    {
        foreach (GuardAI guard in guards)
        {
            if (guard.state == GuardAI.State.Chase) return true;
        }
        return false;
    }

    // The GameManager calls this when a laser or a wrong item alerts a guard
    public void PlayAlarm()
    {
        alarm.Play();
    }

    // The GameManager calls this when the player takes the right artefact
    public void PlayCollect()
    {
        collect.Play();
    }

    // The guard needs a moment to swing, so the sound waits until his fist lands
    public void PlayPunch(float hitTime)
    {
        punch.PlayDelayed(hitTime);
    }

    // The GameManager calls these on the caught screen and the end screen
    public void PlayCaught()
    {
        caught.PlayDelayed(0.4f);   // after the punch
    }

    public void PlayWin()
    {
        win.Play();
    }

    public void PlayLose()
    {
        lose.PlayDelayed(0.4f);   // after the punch
    }
}
