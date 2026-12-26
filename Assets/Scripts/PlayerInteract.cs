using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteract : MonoBehaviour
{
    public Camera playerCamera;
    public float reach = 3f;
    public float maxAngle = 30f;

    void LateUpdate()
    {
        if (Time.timeScale == 0f) return;
        if (GameManager.Instance.isCaught) return;

        Collider item = FindItem();
        if (item == null)
        {
            HUD.Instance.HidePrompt();
            return;
        }

        Vector3 aboveItem = item.bounds.center + Vector3.up * (item.bounds.extents.y + 0.1f);
        HUD.Instance.ShowPrompt("Press E to collect", playerCamera.WorldToScreenPoint(aboveItem));

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            HUD.Instance.HidePrompt();
            TakeItem(item);
        }
    }

    void TakeItem(Collider item)
    {
        Artefact artefact = item.GetComponent<Artefact>();
        if (artefact != null)
        {
            artefact.Steal();
        }
        else
        {
            item.GetComponent<Decoy>().TrySteal();
        }
    }

    Collider FindItem()
    {
        Vector3 eyes = playerCamera.transform.position;
        Collider bestItem = null;
        float bestAngle = maxAngle;

        Collider[] nearby = Physics.OverlapSphere(eyes, reach, Physics.AllLayers, QueryTriggerInteraction.Ignore);
        foreach (Collider thing in nearby)
        {
            if (!IsItem(thing)) continue;

            float angle = Vector3.Angle(playerCamera.transform.forward, thing.bounds.center - eyes);
            if (angle < bestAngle && CanSee(eyes, thing))
            {
                bestItem = thing;
                bestAngle = angle;
            }
        }
        return bestItem;
    }

    bool IsItem(Collider thing)
    {
        return thing.GetComponent<Artefact>() != null || thing.GetComponent<Decoy>() != null;
    }

    bool CanSee(Vector3 eyes, Collider item)
    {
        Vector3 nearTop = item.bounds.center + Vector3.up * (item.bounds.extents.y * 0.8f);
        RaycastHit hit;
        if (Physics.Linecast(eyes, nearTop, out hit, Physics.AllLayers, QueryTriggerInteraction.Ignore))
        {
            return IsItem(hit.collider);
        }
        return true;
    }
}
