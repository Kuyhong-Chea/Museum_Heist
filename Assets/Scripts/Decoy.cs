using UnityEngine;

public class Decoy : MonoBehaviour
{
    public void TrySteal()
    {
        GameManager.Instance.AlertClosestGuard(GameManager.Instance.player.transform.position);
        HUD.Instance.ShowMessage("Wrong item! A guard is coming! Read the riddle again.", 2.5f);
    }
}
