using UnityEngine;

public class Artefact : MonoBehaviour
{
    public string artefactName = "Emperor's Gold Coin";

    [HideInInspector] public bool isStolen = false;

    public void Steal()
    {
        isStolen = true;
        GameManager.Instance.CollectArtefact(this);
        gameObject.SetActive(false);
    }
}
