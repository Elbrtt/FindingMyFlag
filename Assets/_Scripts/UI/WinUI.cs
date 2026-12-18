using UnityEngine;
using UnityEngine.UI;

public class WinUI : MonoBehaviour
{
    [SerializeField] private Button playAgainButton;
    [SerializeField] private Button backButton;

    private void Awake()
    {
        playAgainButton.onClick.AddListener(() =>
        {
            Time.timeScale = 1f;
            SaveSystem.Delete();
            Loader.Load(Loader.Scene.GameplayScene);
        });
        backButton.onClick.AddListener(() =>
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
        if (GameManager.Instance == null) return;
        GameManager.Instance.OnStateChanged -= HandleStateChanged;
    }

    private void HandleStateChanged(GameState state)
    {
        gameObject.SetActive(state == GameState.Won);
    }
}
