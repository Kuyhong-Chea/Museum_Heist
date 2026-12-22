using UnityEngine;
using UnityEngine.AI;

// The castle guard. He is always in one of two states:
//   Patrol = walk from waypoint to waypoint round the museum
//   Chase  = run to where he last saw the player
public class GuardAI : MonoBehaviour
{
    public enum State { Patrol, Chase }

    [Header("Patrol")]
    public Transform[] waypoints;
    public float patrolSpeed = 2.2f;       // slower than the player's walk (3.5)
    public int lookEvery = 4;              // he stops to look around at every 4th waypoint
    public float lookTime = 8f;            // for this many seconds (the length of the looking animation)

    [Header("Chase")]
    public float chaseSpeed = 5f;          // slower than the player's sprint (6), so run to get away
    public float catchDistance = 1.3f;
    public float giveUpTime = 4f;          // how long he looks around before he gives up (seconds)

    [Header("Senses")]
    public Transform eyes;
    public float viewDistance = 16f;            // how far he sees in front of him
    public float viewAngle = 90f;
    public float crouchViewMultiplier = 0.6f;   // he sees a crouching player from only 60% of that distance
    public float closeRange = 6f;               // this close, he also sees you at his sides
    public float closeViewAngle = 200f;
    public float hearingRange = 4f;             // he hears you sprinting this close, even behind him

    [Header("Look")]
    public Animator animator;                   // found by itself in Start

    public State state = State.Patrol;

    NavMeshAgent agent;            // finds the way and walks round walls for us
    PlayerController player;
    int waypointIndex;
    float waitTimer;
    float lostTimer;
    Vector3 lastSeenPosition;
    Vector3 startPosition;
    Quaternion startRotation;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponentInChildren<Animator>();
        player = GameManager.Instance.player;
        startPosition = transform.position;
        startRotation = transform.rotation;
        StartPatrol();
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;   // the game is paused or over
        if (GameManager.Instance.isCaught) return;   // he is busy punching

        // Tell the animation how fast he moves: 0 = look around, 2.2 = walk, 5 = run
        if (animator != null)
        {
            animator.SetFloat("Speed", agent.velocity.magnitude, 0.15f, Time.deltaTime);
        }

        if (state == State.Patrol)
        {
            Patrol();
        }
        else
        {
            Chase();
        }
    }

    // ---------- Patrol ----------

    void StartPatrol()
    {
        state = State.Patrol;
        agent.speed = patrolSpeed;
        waitTimer = 0f;
        agent.SetDestination(waypoints[waypointIndex].position);
    }

    void Patrol()
    {
        if (CanSeePlayer())
        {
            StartChase();
            return;
        }

        if (HasArrived(0.5f))
        {
            // Waypoints 0, 4, 8 and 12 are looking spots (% gives what is left over after dividing)
            float waitTime = 0f;
            if (waypointIndex % lookEvery == 0) waitTime = lookTime;

            // Wait, then walk to the next waypoint
            waitTimer += Time.deltaTime;
            if (waitTimer >= waitTime)
            {
                waitTimer = 0f;
                waypointIndex++;
                if (waypointIndex >= waypoints.Length) waypointIndex = 0;   // back to the first one
                agent.SetDestination(waypoints[waypointIndex].position);
            }
        }
    }

    // ---------- Chase ----------

    void StartChase()
    {
        state = State.Chase;
        agent.speed = chaseSpeed;
        lostTimer = 0f;
        lastSeenPosition = player.transform.position;
        HUD.Instance.ShowMessage("You've been spotted! Run!", 2f);
    }

    void Chase()
    {
        if (CanSeePlayer())
        {
            lastSeenPosition = player.transform.position;
            lostTimer = 0f;

            // Close enough to catch the player? (y = 0 so height doesn't matter)
            Vector3 toPlayer = player.transform.position - transform.position;
            toPlayer.y = 0f;
            if (toPlayer.magnitude < catchDistance)
            {
                GameManager.Instance.PlayerCaught();
                return;
            }
        }
        else if (HasArrived(1f))
        {
            // He is where he last saw the player, but nobody is here
            lostTimer += Time.deltaTime;
            if (lostTimer > giveUpTime)
            {
                StartPatrol();
                return;
            }
        }

        agent.SetDestination(lastSeenPosition);
    }

    // Called by a Scanner when the laser touches the player: run to that spot
    public void Alert(Vector3 position)
    {
        if (state == State.Patrol) StartChase();
        lastSeenPosition = position;
        lostTimer = 0f;
    }

    // ---------- Helpers ----------

    // Is he this close to the place he is walking to?
    bool HasArrived(float distance)
    {
        return !agent.pathPending && agent.remainingDistance < distance;
    }

    bool CanSeePlayer()
    {
        if (GameManager.Instance.IsPlayerSafe()) return false;   // just respawned
        if (player.IsHidden()) return false;                     // crouching in a hiding box

        // Look at the player's head, which is lower when they crouch
        float headHeight = 1.4f;
        float viewRange = viewDistance;
        if (player.isCrouching)
        {
            headHeight = 0.6f;
            viewRange = viewDistance * crouchViewMultiplier;
        }

        Vector3 toPlayer = player.transform.position + Vector3.up * headHeight - eyes.position;
        float distance = toPlayer.magnitude;
        float angle = Vector3.Angle(transform.forward, toPlayer);   // 0 = straight in front of him

        // Hearing
        if (player.isSprinting && distance < hearingRange) return true;

        // Seeing (half the angle is on his left, half on his right)
        bool inFront = distance < viewRange && angle < viewAngle / 2f;
        bool closeBeside = distance < closeRange && angle < closeViewAngle / 2f;
        if (!inFront && !closeBeside) return false;

        // Draw an invisible line to the player. If it hits something else first, that thing is in the way.
        RaycastHit hit;
        if (Physics.Raycast(eyes.position, toPlayer, out hit, distance, Physics.AllLayers, QueryTriggerInteraction.Ignore))
        {
            return hit.transform == player.transform;
        }
        return true;
    }

    // Called by the GameManager when he catches the player: stop, face the player and punch
    public void Punch()
    {
        agent.ResetPath();
        agent.velocity = Vector3.zero;

        Vector3 toPlayer = player.transform.position - transform.position;
        toPlayer.y = 0f;
        transform.rotation = Quaternion.LookRotation(toPlayer);

        if (animator != null)
        {
            animator.CrossFade("Punch", 0.1f);   // blend quickly into the punch animation
        }
    }

    // Called by the GameManager when the player respawns
    public void ResetGuard()
    {
        agent.Warp(startPosition);   // Warp = teleport for a NavMeshAgent
        transform.rotation = startRotation;
        waypointIndex = 0;
        if (animator != null)
        {
            animator.Play("Move");   // back to looking, walking and running
        }
        StartPatrol();
    }
}
