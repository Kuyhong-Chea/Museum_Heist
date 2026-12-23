using UnityEngine;

// A fake treasure. It can't be taken: the player only gets a message.
public class Decoy : MonoBehaviour
{
    // Called by PlayerInteract when the player presses E on this item
    public void TrySteal()
    {
        HUD.Instance.ShowMessage("Wrong item! This is not the artefact you need. Read the riddle again.", 2.5f);
    }
}