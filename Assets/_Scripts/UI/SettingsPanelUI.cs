using System;
using UnityEngine;
using UnityEngine.UI;

public class SettingsPanelUI : MonoBehaviour
{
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

    public void ShowPanel() => gameObject.SetActive(true);
    public void HidePanel() => gameObject.SetActive(false);
}
