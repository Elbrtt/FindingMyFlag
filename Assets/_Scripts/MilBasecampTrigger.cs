using UnityEngine;

public class MilBasecampTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (GameManager.Instance.gameState != GameState.Playing) return;
        if (other.gameObject.TryGetComponent(out Player player))
        {
            if(AudioManager.Instance != null)
                AudioManager.Instance.ChangeMusicSource(AudioManager.Music.military);
        }
    }

    private void OnTriggerExit (Collider other)
    {
        if (GameManager.Instance.gameState != GameState.Playing) return;
        if (other.gameObject.TryGetComponent(out Player player))
        {
            if(AudioManager.Instance != null)
                AudioManager.Instance.ChangeMusicSource(AudioManager.Music.forests);
        }
    }
}
