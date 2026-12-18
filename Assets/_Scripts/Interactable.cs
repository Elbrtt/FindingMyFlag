using UnityEngine;

public class Interactable : MonoBehaviour
{
    [SerializeField] private string flagId;
    private bool collected;

    private void Start()
    {
        if (GameManager.Instance.IsFlagCollected(flagId))
        {
            collected = true;
            gameObject.SetActive(false);
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (collected) return;
        if (other.gameObject.TryGetComponent(out Player player))
        {
            Debug.Log("Object Interacted");
            collected = true;
            GameManager.Instance.AddFlag(flagId);
            gameObject.SetActive(false);
        }
    }

    private void OnValidate()
    {
        if (string.IsNullOrEmpty(flagId)) flagId = System.Guid.NewGuid().ToString();
    }

    [ContextMenu("Regenerate ID")]
    private void RegenerateId() => flagId = System.Guid.NewGuid().ToString();
}
