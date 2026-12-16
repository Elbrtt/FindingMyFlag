using UnityEngine;
using UnityEngine.UI;
using System;

public class MainMenuSettingsPanelUI : MonoBehaviour
{
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider gameVolumeSlider;
    [SerializeField] private Button exitButton;
    public event Action OnBack;

    private void Awake()
    {
        exitButton.onClick.AddListener(() =>
        {
            HidePanel();
            OnBack?.Invoke();
        });
    }

    private void Start()
    {
        if (AudioManager.Instance != null)
        {
            musicSlider.value = AudioManager.Instance.GetMusicVolume();
            gameVolumeSlider.value = AudioManager.Instance.GetGameplayVolume();

        }
        if(AudioManager.Instance != null)
        {
            musicSlider.onValueChanged.AddListener(AudioManager.Instance.SetMusicVolume);
            gameVolumeSlider.onValueChanged.AddListener(AudioManager.Instance.SetGameplayVolume);
        }
    }

    public void ShowPanel() => gameObject.SetActive(true);
    public void HidePanel() => gameObject.SetActive(false);
}
