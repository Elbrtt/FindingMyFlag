using UnityEngine;
using UnityEngine.UI;

public class PlayerDetectedUI : MonoBehaviour
{
    public static PlayerDetectedUI Instance { get; private set; }

    [SerializeField] private Player player;
    [SerializeField] private Button respawnButton;
    [SerializeField] private Button exitButton;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        respawnButton.onClick.AddListener(() =>
        {
            player.ResetDetected();
            player.RestartPlayerToSpawnPoint();
            ToggleDetected();
        });

        exitButton.onClick.AddListener(() =>
        {
            Time.timeScale = 1f;
            Loader.Load(Loader.Scene.MainMenu);
        });
    }

    private void Start()
    {
        gameObject.SetActive(false);
    }

    public void ToggleDetected()
    {
        gameObject.SetActive(!gameObject.activeSelf);
        GameManager.Instance.TogglePauseGame();
    }
}
