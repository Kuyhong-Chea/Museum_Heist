using UnityEngine;

// An invisible box that fills a room. Walking in shows the room's riddle, walking out hides it.
public class RoomRiddle : MonoBehaviour
{
    public string roomName = "Ancient Civilisations";
    [TextArea(2, 4)] public string riddle;
    public Artefact artefact;   // the real treasure in this room

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (artefact.isStolen)
        {
            HUD.Instance.ShowRiddle(roomName, "You already stole the " + artefact.artefactName + " from this room.");
        }
        else
        {
            HUD.Instance.ShowRiddle(roomName, riddle);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            HUD.Instance.HideRiddle();
        }
    }
}
