using System;
using System.Collections.Generic;
using UnityEngine;

public enum GameState{Playing, Paused, Detected, Won}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public Action<GameState> OnStateChanged;
    public Action<int> OnFlagChanged;

    [SerializeField] private Player player;
    [SerializeField] private SpawnPoint firstSpawnPoint;

    private SpawnPoint currentSpawnPoint;
    private HashSet<string> collectedFlagIds = new HashSet<string>();
    private bool loadedFromSave;

    public GameState gameState { get; private set; } = GameState.Playing;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        Time.timeScale = 1f;
        currentSpawnPoint = firstSpawnPoint;

        ApplyCursor(gameState);
        Cursor.visible = false;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.ChangeMusicSource(AudioManager.Music.forests);
        }

        if (SaveSystem.ContinueRequested && SaveSystem.HasSave()) LoadGame();
        SaveSystem.ContinueRequested = false;
    }

    private void Start()
    {
        if (loadedFromSave) player.Respawn();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
            Time.timeScale = 1f;
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }
    }

    private void LoadGame()
    {
        string spawnId = SaveSystem.LoadSpawnId();
        foreach (SpawnPoint sp in FindObjectsByType<SpawnPoint>(FindObjectsSortMode.None))
        {
            if (sp.Id == spawnId)
            {
                currentSpawnPoint = sp;
                break;
            }
        }
        collectedFlagIds = SaveSystem.LoadFlags();
        loadedFromSave = true;
    }

    private void SaveGame()
    {
        if (currentSpawnPoint == null) return;
        SaveSystem.Save(currentSpawnPoint.Id, collectedFlagIds);
    }

    public void SetState(GameState newState)
    {
        if (gameState == newState) return;

        gameState = newState;
        Time.timeScale = newState == GameState.Playing ? 1f : 0f;
        ApplyCursor(newState);

        if (AudioManager.Instance != null)
        {
            if (newState == GameState.Playing) AudioManager.Instance.ResumeMusic();
            else AudioManager.Instance.PauseMusic();
        }

        OnStateChanged?.Invoke(newState);
    }

    private void ApplyCursor(GameState newState)
    {
        Cursor.lockState = newState == GameState.Playing ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = newState == GameState.Playing ? false : true;
    }

    public void TogglePauseGame()
    {
        if (gameState == GameState.Detected || gameState == GameState.Won) return;
        SetState(gameState == GameState.Playing ? GameState.Paused : GameState.Playing);
    }

    public void SetCurrentSpawnPoint(SpawnPoint spawnPoint)
    {
        currentSpawnPoint = spawnPoint;
        SaveGame();
    }
    public SpawnPoint GetCurrentSpawnPoint() => currentSpawnPoint;

    public void AddFlag(string id)
    {
        if (!collectedFlagIds.Add(id)) return;
        OnFlagChanged?.Invoke(collectedFlagIds.Count);
    }

    public bool IsFlagCollected(string id) => collectedFlagIds.Contains(id);
    public int GetFlagScore() => collectedFlagIds.Count;
}
