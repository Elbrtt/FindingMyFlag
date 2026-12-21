using UnityEngine;

public class Interactable : MonoBehaviour
{
    [SerializeField] private string flagId;
    [SerializeField] private ParticleSystem collectFx;
    [SerializeField] private GameObject flagVisual;
    private bool collected;

    private void Start()
    {
        if (GameManager.Instance.IsFlagCollected(flagId))
        {
            collected = true;
            flagVisual.gameObject.SetActive(false);
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (collected) return;
        if (other.gameObject.TryGetComponent(out Player player))
        {
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayGameVolume(AudioManager.GameAudio.flagCollect, transform.position);

            collectFx.Play();
            collected = true;
            GameManager.Instance.AddFlag(flagId);
            flagVisual.gameObject.SetActive(false);

        }
    }

    private void OnValidate()
    {
        if (string.IsNullOrEmpty(flagId)) flagId = System.Guid.NewGuid().ToString();
    }

    [ContextMenu("Regenerate ID")]
    private void RegenerateId() => flagId = System.Guid.NewGuid().ToString();
}
