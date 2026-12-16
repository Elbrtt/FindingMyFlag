using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameplayUI : MonoBehaviour
{
    public static GameplayUI Instance { get; private set; }
    [SerializeField] private TextMeshProUGUI collectedText;
    [SerializeField] private GameObject grabIndicator;
    [SerializeField] private TextMeshProUGUI grabIndicatorText;
    [SerializeField] private Player player;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
        grabIndicator.SetActive(false);
    }

    private void Start()
    {
        GameManager.Instance.OnFlagChanged += UpdateScore;
        UpdateScore(GameManager.Instance.GetFlagScore());
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnFlagChanged -= UpdateScore;
        }
    }

    public void SetGrabIndicator(bool value)
    {
        if(GameInput.Instance != null) grabIndicatorText.text= GameInput.Instance.GetBindingText(GameInput.Binding.Grab);
        grabIndicator.SetActive(value);
    }

    public void UpdateScore(int score) => collectedText.text = $"{score}/3";

}
