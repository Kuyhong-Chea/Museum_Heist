using UnityEngine;

// A wooden hiding box. Crouch inside it and the guard and the laser can't find you.
// Its trigger also covers a small area in front of the box, so the "hold Ctrl" message shows before you go in.
public class HideSpot : MonoBehaviour
{
    // The player only counts as inside when they are this close to the middle of the box (metres)
    public float halfWidth = 0.7f;
    public float halfDepth = 0.4f;

    PlayerController player;   // empty (null) when the player is not near this box

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        player = other.GetComponent<PlayerController>();
        if (!player.isCrouching)
        {
            HUD.Instance.ShowMessage("Hold Ctrl to crouch and hide in the box", 2f);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        other.GetComponent<PlayerController>().isInHideSpot = false;
        player = null;
    }

    void Update()
    {
        if (player == null) return;

        // Where is the player, measured from the middle of the box?
        Vector3 position = transform.InverseTransformPoint(player.transform.position);
        bool insideWidth = Mathf.Abs(position.x) < halfWidth;
        bool insideDepth = Mathf.Abs(position.z) < halfDepth;

        player.isInHideSpot = insideWidth && insideDepth;
    }
}
