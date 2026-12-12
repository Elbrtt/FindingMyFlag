using UnityEngine;
using UnityEngine.UI;

public class SettingsMenuUI : MonoBehaviour
{
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button exitButton;

    [Header("Panels")]
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private SettingsPanelUI settingsPanel;

    private void Awake()
    {
        resumeButton.onClick.AddListener(() => GameManager.Instance.TogglePauseGame());
        settingsButton.onClick.AddListener(OpenSettings);
        exitButton.onClick.AddListener(() =>
        {
            Time.timeScale = 1f;
            Loader.Load(Loader.Scene.MainMenu);
        });

        settingsPanel.OnBack += ShowMainPanel;
    }

    private void Start()
    {
        GameInput.Instance.OnToggleSettings += HandleToggleInput;
        GameManager.Instance.OnStateChanged += HandleStateChanged;
        gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        if (settingsPanel != null)
            settingsPanel.OnBack -= ShowMainPanel;
        if (GameInput.Instance != null)
            GameInput.Instance.OnToggleSettings -= HandleToggleInput;
        if (GameManager.Instance != null)
            GameManager.Instance.OnStateChanged -= HandleStateChanged;
    }

    private void HandleToggleInput() => GameManager.Instance.TogglePauseGame();

    private void HandleStateChanged(GameState state)
    {
        bool show = state == GameState.Paused;
        gameObject.SetActive(show);

        if (show)
        {
            settingsPanel.HidePanel();
            mainPanel.SetActive(true);
        }
    }

    private void OpenSettings()
    {
        mainPanel.SetActive(false);
        settingsPanel.ShowPanel();
    }

    private void ShowMainPanel() => mainPanel.SetActive(true);
}
