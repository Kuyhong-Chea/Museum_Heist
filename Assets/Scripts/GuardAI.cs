using UnityEngine;
using UnityEngine.AI;

public class GuardAI : MonoBehaviour
{
    public enum State { Patrol, Chase }

    [Header("Patrol")]
    public Transform[] waypoints;
    public float patrolSpeed = 2.2f;
    public int lookEvery = 4;
    public float lookTime = 8f;

    [Header("Chase")]
    public float chaseSpeed = 5f;
    public float catchDistance = 1.3f;
    public float giveUpTime = 4f;

    [Header("Senses")]
    public Transform eyes;
    public float viewDistance = 16f;
    public float viewAngle = 90f;
    public float crouchViewMultiplier = 0.6f;
    public float closeRange = 6f;
    public float closeViewAngle = 200f;
    public float hearingRange = 4f;

    [Header("Look")]
    public Animator animator;

    [Header("Sound")]
    public AudioSource heyShout;

    public State state = State.Patrol;

    NavMeshAgent agent;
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
        if (Time.timeScale == 0f) return;
        if (GameManager.Instance.isCaught) return;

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
            float waitTime = 0f;
            if (waypointIndex % lookEvery == 0) waitTime = lookTime;

            waitTimer += Time.deltaTime;
            if (waitTimer >= waitTime)
            {
                waitTimer = 0f;
                waypointIndex++;
                if (waypointIndex >= waypoints.Length) waypointIndex = 0;
                agent.SetDestination(waypoints[waypointIndex].position);
            }
        }
    }

    void StartChase()
    {
        state = State.Chase;
        agent.speed = chaseSpeed;
        lostTimer = 0f;
        lastSeenPosition = player.transform.position;
        HUD.Instance.ShowMessage("You've been spotted! Run!", 2f);
        heyShout.Play();
    }

    void Chase()
    {
        if (CanSeePlayer())
        {
            lastSeenPosition = player.transform.position;
            lostTimer = 0f;

            Vector3 toPlayer = player.transform.position - transform.position;
            toPlayer.y = 0f;
            if (toPlayer.magnitude < catchDistance)
            {
                GameManager.Instance.PlayerCaught(this);
                return;
            }
        }
        else if (HasArrived(1f))
        {
            lostTimer += Time.deltaTime;
            if (lostTimer > giveUpTime)
            {
                StartPatrol();
                return;
            }
        }

        agent.SetDestination(lastSeenPosition);
    }

    public void Alert(Vector3 position)
    {
        if (state == State.Patrol) StartChase();
        lastSeenPosition = position;
        lostTimer = 0f;
    }

    bool HasArrived(float distance)
    {
        return !agent.pathPending && agent.remainingDistance < distance;
    }

    bool CanSeePlayer()
    {
        if (GameManager.Instance.IsPlayerSafe()) return false;
        if (player.IsHidden()) return false;

        float headHeight = 1.4f;
        float viewRange = viewDistance;
        if (player.isCrouching)
        {
            headHeight = 0.6f;
            viewRange = viewDistance * crouchViewMultiplier;
        }

        Vector3 toPlayer = player.transform.position + Vector3.up * headHeight - eyes.position;
        float distance = toPlayer.magnitude;
        float angle = Vector3.Angle(transform.forward, toPlayer);

        if (player.isSprinting && distance < hearingRange) return true;

        bool inFront = distance < viewRange && angle < viewAngle / 2f;
        bool closeBeside = distance < closeRange && angle < closeViewAngle / 2f;
        if (!inFront && !closeBeside) return false;

        RaycastHit hit;
        if (Physics.Raycast(eyes.position, toPlayer, out hit, distance, Physics.AllLayers, QueryTriggerInteraction.Ignore))
        {
            return hit.transform == player.transform;
        }
        return true;
    }

    public void Punch()
    {
        agent.ResetPath();
        agent.velocity = Vector3.zero;

        Vector3 toPlayer = player.transform.position - transform.position;
        toPlayer.y = 0f;
        transform.rotation = Quaternion.LookRotation(toPlayer);

        if (animator != null)
        {
            animator.CrossFade("Punch", 0.1f);
        }
    }

    public void ResetGuard()
    {
        agent.Warp(startPosition);
        transform.rotation = startRotation;
        waypointIndex = 0;
        if (animator != null)
        {
            animator.Play("Move");
        }
        StartPatrol();
    }
}
