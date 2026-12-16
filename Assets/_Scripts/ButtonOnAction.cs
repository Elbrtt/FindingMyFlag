using UnityEngine;
using UnityEngine.UI;

public class ButtonOnAction : MonoBehaviour
{
    private Button button;

    private void Awake()
    {
        button = GetComponent<Button>();
    }

    private void Start()
    {
        if(AudioManager.Instance != null)
        {
            button.onClick.AddListener(() =>
            {
                AudioManager.Instance.PlayGameVolume(AudioManager.GameAudio.uiClick,Vector3.zero);
            });
        }
    }

}
