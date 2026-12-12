using System.Collections;
using UnityEngine;

public class WatchTowerCollider : MonoBehaviour
{
    [SerializeField] private float delayDuration = 0.5f;

    private Coroutine detectRoutine;

    private void OnTriggerEnter(Collider other)
    {
        if (detectRoutine != null) return;

        if (other.TryGetComponent(out Player player))
        {
            if (player == null || player.IsPlayerDetected()) return;
            detectRoutine = StartCoroutine(DelayDetection(player));
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent(out Player player))
        {
            CancelDetection();
        }
    }

    private void OnDisable() => CancelDetection();

    private void CancelDetection()
    {
        if (detectRoutine == null) return;
        StopCoroutine(detectRoutine);
        detectRoutine = null;
    }

    private IEnumerator DelayDetection(Player player)
    {
        yield return new WaitForSeconds(delayDuration);
        detectRoutine = null;
        player.OnDetected();
    }
}
