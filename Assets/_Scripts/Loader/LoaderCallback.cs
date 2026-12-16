using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoaderCallback : MonoBehaviour
{
    [SerializeField] private float startLoadingTime = 0.5f;
    private void Start()
    {
        StartCoroutine(LoadSequence());
        if (AudioManager.Instance != null) AudioManager.Instance.ChangeMusicSource(AudioManager.Music.none);
    }

    private IEnumerator LoadSequence()
    {
        yield return new WaitForSeconds(startLoadingTime);

        SceneManager.LoadScene(Loader.GetTargetScene().ToString());
    }
}
