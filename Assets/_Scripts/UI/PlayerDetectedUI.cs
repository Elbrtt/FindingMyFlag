using UnityEngine;
using UnityEngine.UI;

public class PlayerDetectedUI : MonoBehaviour
{

    [SerializeField] private Player player;
    [SerializeField] private Button respawnButton;
    [SerializeField] private Button exitButton;

    private void Awake()
    {
        respawnButton.onClick.AddListener(() =>
        {
            player.Respawn();
        });

        exitButton.onClick.AddListener(() =>
        {
            Time.timeScale = 1f;
            Loader.Load(Loader.Scene.MainMenu);
        });
    }

    private void Start()
    {
        GameManager.Instance.OnStateChanged += HandleStateChanged;
        gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null) GameManager.Instance.OnStateChanged -= HandleStateChanged;
    }

    private void HandleStateChanged(GameState newState)
    {
        gameObject.SetActive(newState == GameState.Detected ? true : false);
    }
}
