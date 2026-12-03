using UnityEngine;

public class Interactable : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.TryGetComponent(out Player player))
        {
            Debug.Log("Object Interacted");
            Destroy(gameObject, 3f);
        }
    }
}
