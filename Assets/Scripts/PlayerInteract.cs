using UnityEngine;
using UnityEngine.InputSystem;

// Finds the item the player is looking at, shows "Press E to collect" on it, and takes it when E is pressed.
// Real artefacts and decoys show the same words, so the player must solve the riddle.
public class PlayerInteract : MonoBehaviour
{
    public Camera playerCamera;
    public float reach = 3f;       // how far away you can grab things (metres)
    public float maxAngle = 30f;   // how far from the middle of the view an item can be (degrees)

    // LateUpdate runs after the camera has moved, so the words stay on the item
    void LateUpdate()
    {
        if (Time.timeScale == 0f) return;   // the game is paused or over
        if (GameManager.Instance.isCaught) return;

        Collider item = FindItem();
        if (item == null)
        {
            HUD.Instance.HidePrompt();
            return;
        }

        // Show the words just above the item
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
            artefact.Steal();                        // the real one
        }
        else
        {
            item.GetComponent<Decoy>().TrySteal();   // a fake one
        }
    }

    // Looks at everything close to the player and returns the item nearest to the middle of the view
    Collider FindItem()
    {
        Vector3 eyes = playerCamera.transform.position;
        Collider bestItem = null;
        float bestAngle = maxAngle;

        Collider[] nearby = Physics.OverlapSphere(eyes, reach, Physics.AllLayers, QueryTriggerInteraction.Ignore);
        foreach (Collider thing in nearby)
        {
            if (!IsItem(thing)) continue;   // skip walls, floors and furniture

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

    // Draws an invisible line from the eyes to the item. A wall or furniture in between blocks it.
    bool CanSee(Vector3 eyes, Collider item)
    {
        Vector3 nearTop = item.bounds.center + Vector3.up * (item.bounds.extents.y * 0.8f);
        RaycastHit hit;
        if (Physics.Linecast(eyes, nearTop, out hit, Physics.AllLayers, QueryTriggerInteraction.Ignore))
        {
            return IsItem(hit.collider);
        }
        return true;   // nothing in the way
    }
}
