using System.Collections;
using UnityEngine;

public class FinishPoint : MonoBehaviour
{
    [SerializeField] private int totalFlagRequired = 3;
    private float timeUntilWon = 0.5f;
    private void OnTriggerEnter(Collider other)
    {
        if (GameManager.Instance.gameState != GameState.Playing) return;
        if (other.gameObject.TryGetComponent(out Player player))
        {
            if(GameManager.Instance.GetFlagScore() >=totalFlagRequired)StartCoroutine(DelayWin());
        }
    }

    private IEnumerator DelayWin()
    {
        yield return new WaitForSeconds(timeUntilWon);
        GameManager.Instance.SetState(GameState.Won);
    }
}
