using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingsPanelUI : MonoBehaviour
{
    private const string WAITING_BIND = "WaitBind";

    [SerializeField] private Button exitButton;

    [Header("Movement")]
    [SerializeField] private Button moveForward;
    [SerializeField] private TextMeshProUGUI moveForwardText;
    [SerializeField] private Button moveBackward;
    [SerializeField] private TextMeshProUGUI moveBackwardText;
    [SerializeField] private Button moveLeft;
    [SerializeField] private TextMeshProUGUI moveLeftText;
    [SerializeField] private Button moveRight;
    [SerializeField] private TextMeshProUGUI moveRightText;

    [Header("Grab")]
    [SerializeField] private Button grabBtn;
    [SerializeField] private TextMeshProUGUI grabText;

    [Header("Audio")]
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider gameVolumeSlider;
    public event Action OnBack;

    private void Awake()
    {
        if(AudioManager.Instance != null)
        {
            musicSlider.value = AudioManager.Instance.GetMusicVolume();
            gameVolumeSlider.value = AudioManager.Instance.GetGameplayVolume();

        }
        exitButton.onClick.AddListener(() =>
        {
            HidePanel();
            OnBack?.Invoke();
        });

        moveForward.onClick.AddListener(() =>
        {
            RebindBinding(GameInput.Binding.Move_Up,moveForward.GetComponent<Animator>());
        });

        moveBackward.onClick.AddListener(() =>
        {
            RebindBinding(GameInput.Binding.Move_Down,moveBackward.GetComponent<Animator>());
        });

        moveLeft.onClick.AddListener(() =>
        {
            RebindBinding(GameInput.Binding.Move_Left,moveLeft.GetComponent<Animator>());
        });

        moveRight.onClick.AddListener(() =>
        {
            RebindBinding(GameInput.Binding.Move_Right,moveRight.GetComponent<Animator>());
        });

        grabBtn.onClick.AddListener(() =>
        {
            RebindBinding(GameInput.Binding.Grab,grabBtn.GetComponent<Animator>());
        });
    }

    private void Start()
    {
        if(AudioManager.Instance != null)
        {
            musicSlider.onValueChanged.AddListener(AudioManager.Instance.SetMusicVolume);
            gameVolumeSlider.onValueChanged.AddListener(AudioManager.Instance.SetGameplayVolume);
        }
        UpdateControlsVisual();
    }

    private void UpdateControlsVisual()
    {
        moveForwardText.text = GameInput.Instance.GetBindingText(GameInput.Binding.Move_Up);
        moveBackwardText.text = GameInput.Instance.GetBindingText(GameInput.Binding.Move_Down);
        moveLeftText.text = GameInput.Instance.GetBindingText(GameInput.Binding.Move_Left);
        moveRightText.text = GameInput.Instance.GetBindingText(GameInput.Binding.Move_Right);
        grabText.text = GameInput.Instance.GetBindingText(GameInput.Binding.Grab);
    }

    private void RebindBinding(GameInput.Binding binding, Animator animator)
    {
        animator.SetBool(WAITING_BIND, true);

        GameInput.Instance.RebindBinding(binding, () =>
        {
            animator.SetBool(WAITING_BIND, false);
            UpdateControlsVisual();
        });
    }

    public void ShowPanel() => gameObject.SetActive(true);
    public void HidePanel() => gameObject.SetActive(false);
}
