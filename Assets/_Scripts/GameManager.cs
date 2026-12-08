using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    private bool isGamePaused;
    private int collectedFlag = 0;
    [SerializeField] private SpawnPoint firstSpawnPoint;

    private SpawnPoint currentSpawnPoint;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        currentSpawnPoint = firstSpawnPoint;
    }

    public void TogglePauseGame()
    {
        isGamePaused = !isGamePaused;
        if (isGamePaused) Time.timeScale = 0f;
        else Time.timeScale = 1f;
    }

    public void SetCurrentSpawnPoint(SpawnPoint spawnPoint)
    {
        if (currentSpawnPoint == spawnPoint) return;
        currentSpawnPoint = spawnPoint;
    }
    public SpawnPoint GetCurrentSpawnPoint() => currentSpawnPoint;
    public void IncreaseFlag() => collectedFlag++;
    public int GetFlagScore() => collectedFlag;
}
