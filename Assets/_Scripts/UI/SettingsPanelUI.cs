using System;
using UnityEngine;
using UnityEngine.UI;

public class SettingsPanelUI : MonoBehaviour
{
    [SerializeField] private Button exitButton;

    public Action OnTogglePrevPanel;

    private void Awake()
    {
        exitButton.onClick.AddListener(() =>
        {
            HidePanel();
            OnTogglePrevPanel?.Invoke();
        });
    }

    private void Start()
    {
        HidePanel();
    }

    public void SetPrevPanel(Action func) => OnTogglePrevPanel = func;
    public void HidePanel() => gameObject.SetActive(false);
    public void ShowPanel() => gameObject.SetActive(true);
}
