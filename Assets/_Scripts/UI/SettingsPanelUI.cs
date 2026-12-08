using System;
using UnityEngine;
using UnityEngine.UI;

public class SettingsPanelUI : MonoBehaviour
{
    [SerializeField] private Button exitButton;

    public Action boo;

    private void Awake()
    {
        exitButton.onClick.AddListener(() =>
        {
            HidePanel();
            boo?.Invoke();
        });
    }

    private void Start()
    {
        HidePanel();
    }

    public void HidePanel() => gameObject.SetActive(false);

    public void ShowPanel() => gameObject.SetActive(true);
}
