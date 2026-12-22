using UnityEngine;

// A laser on the ceiling in the middle of a room. It shines a flat red sheet of light that spins round.
// If the light touches the player, the alarm goes off and the guard runs to that spot.
// The player is safe behind a display wall or inside a hiding box.
//
//   lamp            The light is a triangle: from the lamp, straight down to the floor,
//    |\             and along the floor to the edge of the room.
//    |  \
//    |____\
public class Scanner : MonoBehaviour
{
    public float turnSpeed = 45f;          // degrees per second
    public Rect room;                      // the floor of the room (x = world X, y = world Z)
    public float touchWidth = 0.4f;        // how close to the light counts as touching it
    public float ceilingHeight = 10f;
    public float alarmCooldown = 3f;       // seconds before the alarm can go off again
    public MeshFilter sheet;               // draws the red light

    PlayerController player;
    CharacterController playerBody;
    GuardAI guard;
    Mesh lightMesh;
    float cooldownTimer;

    float reach;          // distance from the middle of the room to its edge, along the light

    // The display wall that the light is hitting now (distances are from the middle of the room)
    bool hitsWall;
    float wallFront;      // distance to its near side
    float wallBack;       // distance to its far side
    float wallTop;        // its height

    void Start()
    {
        player = GameManager.Instance.player;
        playerBody = player.GetComponent<CharacterController>();
        guard = FindFirstObjectByType<GuardAI>();
        lightMesh = new Mesh();
        sheet.mesh = lightMesh;
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;   // the game is paused or over

        transform.Rotate(0f, turnSpeed * Time.deltaTime, 0f);

        reach = DistanceToRoomEdge();
        FindDisplayWall();
        DrawLight();

        cooldownTimer -= Time.deltaTime;
        if (cooldownTimer <= 0f && IsTouchingPlayer())
        {
            cooldownTimer = alarmCooldown;
            HUD.Instance.ShowMessage("LASER ALARM! The guard is coming!", 2.5f);
            guard.Alert(player.transform.position);
        }
    }

    bool IsTouchingPlayer()
    {
        if (player.IsHidden() || GameManager.Instance.IsPlayerSafe()) return false;

        // Where is the player, measured from the scanner? z = along the light, x = to the side of it
        Vector3 position = transform.InverseTransformPoint(player.transform.position);
        if (position.z < 0f || position.z > reach) return false;
        if (Mathf.Abs(position.x) > touchWidth) return false;

        // Behind a display wall, the player is safe until the light coming over the wall reaches their head
        if (hitsWall && position.z > wallFront && position.z < WhereLightLands(playerBody.height)) return false;

        return true;
    }

    // Light that passes over the top of the display wall keeps going down.
    // This returns how far away it is when it has come down to the given height (0 = the floor).
    float WhereLightLands(float height)
    {
        float dropToWallTop = ceilingHeight - wallTop;
        float dropToHeight = ceilingHeight - height;
        return wallBack * dropToHeight / dropToWallTop;
    }

    // How far is it from the middle of the room to its edge, in the direction of the light?
    float DistanceToRoomEdge()
    {
        Vector3 position = transform.position;
        Vector3 direction = transform.forward;
        float distance = 40f;

        // Check the edge on each side the light points to, and keep the nearest one
        if (direction.x > 0.001f) distance = Mathf.Min(distance, (room.xMax - position.x) / direction.x);
        if (direction.x < -0.001f) distance = Mathf.Min(distance, (room.xMin - position.x) / direction.x);
        if (direction.z > 0.001f) distance = Mathf.Min(distance, (room.yMax - position.z) / direction.z);
        if (direction.z < -0.001f) distance = Mathf.Min(distance, (room.yMin - position.z) / direction.z);

        return distance;
    }

    // Looks along the light for an object called "DisplayWall"
    void FindDisplayWall()
    {
        hitsWall = false;
        Vector3 start = transform.position + Vector3.up * 0.3f;
        Vector3 end = start + transform.forward * reach;

        // Look from the middle of the room outwards: this finds the near side of the wall
        foreach (RaycastHit hit in Physics.RaycastAll(start, transform.forward, reach))
        {
            if (hit.collider.name == "DisplayWall")
            {
                hitsWall = true;
                wallFront = hit.distance;
                wallBack = hit.distance;
                wallTop = hit.collider.bounds.max.y;
            }
        }

        // Look back from the edge of the room: this finds the far side of the wall
        foreach (RaycastHit hit in Physics.RaycastAll(end, -transform.forward, reach))
        {
            if (hit.collider.name == "DisplayWall")
            {
                wallBack = reach - hit.distance;
            }
        }
    }

    // Builds the red shape out of triangles. Every 3 numbers in "triangles" are 3 corners from the list.
    // Each triangle is listed twice, so it can be seen from both sides.
    void DrawLight()
    {
        Vector3 lamp = new Vector3(0f, ceilingHeight, 0f);
        Vector3 floorMiddle = new Vector3(0f, 0.02f, 0f);
        Vector3 floorEdge = new Vector3(0f, 0.02f, reach);

        lightMesh.Clear();
        if (!hitsWall)
        {
            // One big triangle
            lightMesh.vertices = new Vector3[] { lamp, floorMiddle, floorEdge };
            lightMesh.triangles = new int[] { 0, 1, 2,   0, 2, 1 };
        }
        else
        {
            // The light stops at the display wall, and the rest goes over the top and lands behind it
            Vector3 wallBottom = new Vector3(0f, 0.02f, wallFront);
            Vector3 wallEdge = new Vector3(0f, wallTop, wallFront);
            Vector3 landing = new Vector3(0f, 0.02f, Mathf.Min(WhereLightLands(0f), reach));

            lightMesh.vertices = new Vector3[] { lamp, floorMiddle, wallBottom, wallEdge, landing, floorEdge };
            lightMesh.triangles = new int[]
            {
                0, 1, 2,   0, 2, 1,    // from the lamp down to the floor in front of the wall
                0, 2, 3,   0, 3, 2,    // from the lamp to the side of the wall
                0, 4, 5,   0, 5, 4     // over the top, landing behind the wall
            };
        }
        lightMesh.RecalculateBounds();
    }
}
