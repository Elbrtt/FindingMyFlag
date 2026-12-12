using UnityEngine;

public class Interactable : MonoBehaviour
{
    private bool collected;
    private void OnTriggerEnter(Collider other)
    {
        if (collected) return;
        if(other.gameObject.TryGetComponent(out Player player))
        {
            Debug.Log("Object Interacted");
            collected = true;
            GameManager.Instance.AddFlag();
            Destroy(gameObject, 0.1f);
        }
    }
}
