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

    public void UpdateScore()
    {
        GameManager.Instance.IncreaseFlag();
        collectedText.text = $"Collected Flag: {GameManager.Instance.GetFlagScore()}";
    }

}
