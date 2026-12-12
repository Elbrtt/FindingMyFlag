using System;
using UnityEngine;

public enum GameState{Playing, Paused, Detected, Won}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public Action<GameState> OnStateChanged;
    public Action<int> OnFlagChanged;

    [SerializeField] private SpawnPoint firstSpawnPoint;

    private SpawnPoint currentSpawnPoint;
    private int collectedFlag = 0;

    public GameState gameState { get; private set; } = GameState.Playing;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        Time.timeScale = 1f;
        currentSpawnPoint = firstSpawnPoint;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
            Time.timeScale = 1f;
        }
    }

    public void SetState(GameState newState)
    {
        if (gameState == newState) return;
        gameState = newState;
        Time.timeScale = newState == GameState.Playing ? 1f : 0f;
        OnStateChanged?.Invoke(newState);
    }

    public void TogglePauseGame()
    {
        if (gameState == GameState.Detected || gameState == GameState.Won) return;
        SetState(gameState == GameState.Playing ? GameState.Paused : GameState.Playing);
    }

    public void SetCurrentSpawnPoint(SpawnPoint spawnPoint)=> currentSpawnPoint = spawnPoint;
    public SpawnPoint GetCurrentSpawnPoint() => currentSpawnPoint;

    public void AddFlag()
    {
        collectedFlag++;
        OnFlagChanged?.Invoke(collectedFlag);
    }
    public int GetFlagScore() => collectedFlag;
}
