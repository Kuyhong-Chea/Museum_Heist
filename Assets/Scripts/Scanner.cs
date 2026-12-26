using UnityEngine;

public class Scanner : MonoBehaviour
{
    public float turnSpeed = 45f;
    public Rect room;
    public float touchWidth = 0.4f;
    public float ceilingHeight = 10f;
    public float alarmCooldown = 3f;
    public MeshFilter sheet;

    PlayerController player;
    CharacterController playerBody;
    Mesh lightMesh;
    float cooldownTimer;

    float reach;

    bool hitsWall;
    float wallFront;
    float wallBack;
    float wallTop;

    void Start()
    {
        player = GameManager.Instance.player;
        playerBody = player.GetComponent<CharacterController>();
        lightMesh = new Mesh();
        sheet.mesh = lightMesh;
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;

        transform.Rotate(0f, turnSpeed * Time.deltaTime, 0f);

        reach = DistanceToRoomEdge();
        FindDisplayWall();
        DrawLight();

        cooldownTimer -= Time.deltaTime;
        if (cooldownTimer <= 0f && IsTouchingPlayer())
        {
            cooldownTimer = alarmCooldown;
            GameManager.Instance.AlertClosestGuard(player.transform.position);
            HUD.Instance.ShowMessage("LASER ALARM! A guard is coming!", 2.5f);
        }
    }

    bool IsTouchingPlayer()
    {
        if (player.IsHidden() || GameManager.Instance.IsPlayerSafe()) return false;

        Vector3 position = transform.InverseTransformPoint(player.transform.position);
        if (position.z < 0f || position.z > reach) return false;
        if (Mathf.Abs(position.x) > touchWidth) return false;

        if (hitsWall && position.z > wallFront && position.z < WhereLightLands(playerBody.height)) return false;

        return true;
    }

    float WhereLightLands(float height)
    {
        float dropToWallTop = ceilingHeight - wallTop;
        float dropToHeight = ceilingHeight - height;
        return wallBack * dropToHeight / dropToWallTop;
    }

    float DistanceToRoomEdge()
    {
        Vector3 position = transform.position;
        Vector3 direction = transform.forward;
        float distance = 40f;

        if (direction.x > 0.001f) distance = Mathf.Min(distance, (room.xMax - position.x) / direction.x);
        if (direction.x < -0.001f) distance = Mathf.Min(distance, (room.xMin - position.x) / direction.x);
        if (direction.z > 0.001f) distance = Mathf.Min(distance, (room.yMax - position.z) / direction.z);
        if (direction.z < -0.001f) distance = Mathf.Min(distance, (room.yMin - position.z) / direction.z);

        return distance;
    }

    void FindDisplayWall()
    {
        hitsWall = false;
        Vector3 start = transform.position + Vector3.up * 0.3f;
        Vector3 end = start + transform.forward * reach;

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

        foreach (RaycastHit hit in Physics.RaycastAll(end, -transform.forward, reach))
        {
            if (hit.collider.name == "DisplayWall")
            {
                wallBack = reach - hit.distance;
            }
        }
    }

    void DrawLight()
    {
        Vector3 lamp = new Vector3(0f, ceilingHeight, 0f);
        Vector3 floorMiddle = new Vector3(0f, 0.02f, 0f);
        Vector3 floorEdge = new Vector3(0f, 0.02f, reach);

        lightMesh.Clear();
        if (!hitsWall)
        {
            lightMesh.vertices = new Vector3[] { lamp, floorMiddle, floorEdge };
            lightMesh.triangles = new int[] { 0, 1, 2,   0, 2, 1 };
        }
        else
        {
            Vector3 wallBottom = new Vector3(0f, 0.02f, wallFront);
            Vector3 wallEdge = new Vector3(0f, wallTop, wallFront);
            Vector3 landing = new Vector3(0f, 0.02f, Mathf.Min(WhereLightLands(0f), reach));

            lightMesh.vertices = new Vector3[] { lamp, floorMiddle, wallBottom, wallEdge, landing, floorEdge };
            lightMesh.triangles = new int[]
            {
                0, 1, 2,   0, 2, 1,
                0, 2, 3,   0, 3, 2,
                0, 4, 5,   0, 5, 4
            };
        }
        lightMesh.RecalculateBounds();
    }
}
