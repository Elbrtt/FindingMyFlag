using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameplayUI : MonoBehaviour
{
    public static GameplayUI Instance { get; private set; }
    [SerializeField] private TextMeshProUGUI collectedText;
    [SerializeField] private Player player;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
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

    public void UpdateScore(int score) => collectedText.text = $"Collected Flag: {score}/3";

}
