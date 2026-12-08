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
            ToggleMenu();
        });

        settingsButton.onClick.AddListener(() =>
        {
            settingsPanel.ShowPanel();
            settingsPanel.SetPrevPanel(() => mainPanel.SetActive(true)); //revamp nanti masih rawan bug
            mainPanel.SetActive(false);
        });

        exitButton.onClick.AddListener(() =>
        {
            Time.timeScale = 1f;
            Loader.Load(Loader.Scene.MainMenu);
        });

    }

    private void Start()
    {
        GameInput.Instance.OnToggleSettings += ToggleMenu;
        gameObject.SetActive(false);
    }

    private void ToggleMenu()
    {

        if (player.IsPlayerDetected()) return;

        GameManager.Instance.TogglePauseGame();
        gameObject.SetActive(!gameObject.activeSelf);
    }

    private void OnDestroy()
    {
        GameInput.Instance.OnToggleSettings -= ToggleMenu;
    }
}
