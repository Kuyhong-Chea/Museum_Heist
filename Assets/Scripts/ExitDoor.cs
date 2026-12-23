using UnityEngine;

// An invisible box at the lobby exit. Walking into it with all 3 artefacts wins the game.
public class ExitDoor : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.Instance.TryExit();
        }
    }
}
