using UnityEngine;

public class HideSpot : MonoBehaviour
{
    public float halfWidth = 0.7f;
    public float halfDepth = 0.4f;

    PlayerController player;

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        player = other.GetComponent<PlayerController>();
        if (!player.isCrouching)
        {
            HUD.Instance.ShowMessage("Hold Shift to crouch and hide in the box", 2f);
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

        Vector3 position = transform.InverseTransformPoint(player.transform.position);
        bool insideWidth = Mathf.Abs(position.x) < halfWidth;
        bool insideDepth = Mathf.Abs(position.z) < halfDepth;

        player.isInHideSpot = insideWidth && insideDepth;
    }
}
