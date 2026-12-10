using UnityEngine;
using UnityEngine.UI;

public class SettingsMenuUI : MonoBehaviour
{
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button exitButton;
    [SerializeField] private Player player;

    [Header("Panels")]
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private SettingsPanelUI settingsPanel;

    private void Awake()
    {
        resumeButton.onClick.AddListener(() =>
        {
            GameManager.Instance.TogglePauseGame();
        });

        settingsButton.onClick.AddListener(() =>
        {
            mainPanel.SetActive(false);
            settingsPanel.SetPrevPanel(() => mainPanel.SetActive(true)); //revamp nanti masih rawan bug
            settingsPanel.ShowPanel();
        });

        exitButton.onClick.AddListener(() =>
        {
            Time.timeScale = 1f;
            Loader.Load(Loader.Scene.MainMenu);
        });

    }

    private void Start()
    {
        GameInput.Instance.OnToggleSettings += HandleToggleInput;
        gameObject.SetActive(false);
    }

    private void HandleToggleInput()
    {
        if (player.IsPlayerDetected()) return;

        GameManager.Instance.TogglePauseGame();
        gameObject.SetActive(!gameObject.activeSelf);
    }

    private void OnDestroy()
    {
        if(GameManager.Instance != null) GameInput.Instance.OnToggleSettings -= HandleToggleInput;
    }
}
