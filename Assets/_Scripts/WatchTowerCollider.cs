using System.Collections;
using UnityEngine;

public class WatchTowerCollider : MonoBehaviour
{
    [SerializeField] private float delayDuration = 0.5f;

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out Player player))
        {
            if (player.IsPlayerDetected()) return;
            StartCoroutine(DelayDetection(player));
        }
    }

    private IEnumerator DelayDetection(Player player)
    {
        yield return new WaitForSeconds(delayDuration);

        player.OnDetected();
    }
}
