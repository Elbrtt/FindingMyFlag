using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class WinUI : MonoBehaviour
{
    [SerializeField] private VideoPlayer videoPlayer;
    [SerializeField] private float fadeDuration = 1f;

    [SerializeField] private CanvasGroup buttonsGroup; // parent kedua button + CanvasGroup
    [SerializeField] private Button playAgainButton;
    [SerializeField] private Button backButton;

    private bool finished;

    private void Awake()
    {
        playAgainButton.onClick.AddListener(() =>
        {
            Time.timeScale = 1f;
            Loader.Load(Loader.Scene.GameplayScene);
        });
        backButton.onClick.AddListener(() =>
        {
            Time.timeScale = 1f;
            Loader.Load(Loader.Scene.MainMenu);
        });

        videoPlayer.playOnAwake = false;
        videoPlayer.isLooping = false;
        videoPlayer.timeUpdateMode = VideoTimeUpdateMode.UnscaledGameTime;
    }

    private void Start()
    {
        GameManager.Instance.OnStateChanged += HandleStateChanged;
        HideButtons();
        gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnStateChanged -= HandleStateChanged;
        videoPlayer.loopPointReached -= OnVideoFinished;
    }

    private void HandleStateChanged(GameState state)
    {
        if (state != GameState.Won)
        {
            gameObject.SetActive(false);
            return;
        }

        gameObject.SetActive(true);
        StartCoroutine(PlayCutscene());
    }

    private IEnumerator PlayCutscene()
    {
        finished = false;
        HideButtons();

        videoPlayer.loopPointReached += OnVideoFinished;
        videoPlayer.Prepare();
        while (!videoPlayer.isPrepared) yield return null;

        videoPlayer.Play();
        while (!finished) yield return null;

        yield return FadeInButtons();
    }

    private void OnVideoFinished(VideoPlayer vp)
    {
        vp.loopPointReached -= OnVideoFinished;
        finished = true;
    }

    private void HideButtons()
    {
        buttonsGroup.alpha = 0f;
        buttonsGroup.interactable = false;
        buttonsGroup.blocksRaycasts = false;
    }

    private IEnumerator FadeInButtons()
    {
        float t = 0f;
        while (t < fadeDuration)
        {
            t += Time.unscaledDeltaTime;
            buttonsGroup.alpha = Mathf.Clamp01(t / fadeDuration);
            yield return null;
        }
        buttonsGroup.alpha = 1f;
        buttonsGroup.interactable = true;
        buttonsGroup.blocksRaycasts = true;
    }
}
