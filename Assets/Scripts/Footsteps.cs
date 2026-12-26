using UnityEngine;

// Used by the player and both guards
public class Footsteps : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip[] stepSounds;
    public float stepLength = 1.6f;

    // Footsteps are turned off. Tick this in the Inspector to bring them back
    public bool playFootsteps = false;

    PlayerController player;
    Vector3 lastPosition;
    float distanceWalked;

    void Start()
    {
        // The guards have no PlayerController, so for them this stays empty
        player = GetComponent<PlayerController>();
        lastPosition = transform.position;
    }

    void Update()
    {
        if (!playFootsteps) return;

        Vector3 movement = transform.position - lastPosition;
        movement.y = 0f;
        lastPosition = transform.position;

        // A big jump means a respawn, not a step
        if (movement.magnitude > 1f) return;

        // Crouching is silent
        if (player != null && player.isCrouching) return;

        distanceWalked += movement.magnitude;
        if (distanceWalked >= stepLength)
        {
            distanceWalked = 0f;
            int number = Random.Range(0, stepSounds.Length);
            audioSource.PlayOneShot(stepSounds[number]);
        }
    }
}
