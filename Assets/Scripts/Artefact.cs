using UnityEngine;

// A real treasure. The player must collect all 3 of them.
public class Artefact : MonoBehaviour
{
    public string artefactName = "Emperor's Gold Coin";

    [HideInInspector] public bool isStolen = false;

    // Called by PlayerInteract when the player presses E on this item
    public void Steal()
    {
        isStolen = true;
        GameManager.Instance.CollectArtefact(this);
        gameObject.SetActive(false);   // hide it: the player has it now
    }
}
