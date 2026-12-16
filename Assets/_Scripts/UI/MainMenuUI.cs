using UnityEngine;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{
    [SerializeField] private Button playButton;
    [SerializeField] private Button settingButton;
    [SerializeField] private Button exitButton;

    [SerializeField] private GameObject mainPanel;
    [SerializeField] private MainMenuSettingsPanelUI settingsPanel;

    private void Awake()
    {
        playButton.onClick.AddListener(() =>
        {
            Loader.Load(Loader.Scene.GameplayScene);
        });

        settingButton.onClick.AddListener(OpenSettings);

        exitButton.onClick.AddListener(() =>
        {
            Application.Quit();
        });

        settingsPanel.OnBack += ShowMainPanel;
    }

    private void Start()
    {
        Time.timeScale = 1f;
        AudioManager.Instance.ChangeMusicSource(AudioManager.Music.mainMenu);
        settingsPanel.HidePanel();
    }

    private void OpenSettings()
    {
        mainPanel.SetActive(false);
        settingsPanel.ShowPanel();
    }

    private void ShowMainPanel() => mainPanel.SetActive(true);
}
