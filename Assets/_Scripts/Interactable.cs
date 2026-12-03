using UnityEngine;

public class Interactable : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.TryGetComponent(out Player player))
        {
            Debug.Log("Object Interacted");
            GameplayUI.Instance.UpdateScore();
            Destroy(gameObject, 0.1f);
        }
    }
}
