using UnityEngine;

public class SpawnPoint : MonoBehaviour
{
    [SerializeField] private string spawnId;
    public string Id => spawnId;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.gameObject.TryGetComponent(out Player player)) return;
        Debug.Log($"{other.gameObject.transform} Entered");

        GameManager.Instance.SetCurrentSpawnPoint(this);

    }

    private void OnValidate()
    {
        if (string.IsNullOrEmpty(spawnId)) spawnId = System.Guid.NewGuid().ToString();
    }

    [ContextMenu("Regenerate ID")]
    private void RegenerateId() => spawnId = System.Guid.NewGuid().ToString();
}
