using UnityEngine;

public class SpawnPoint : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (!other.gameObject.TryGetComponent(out Player player)) return;
        Debug.Log($"{other.gameObject.transform} Entered");

        GameManager.Instance.SetCurrentSpawnPoint(this);

    }
}
