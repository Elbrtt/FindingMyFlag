using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [SerializeField] private AudioSourceSO audioSourceSO;

    private const string GAME_VOLUME_SAVE = "gameVolumeSettings";
    private const string MUSIC_SAVE = "musicSettings";

    public enum Music
    {
        none,
        mainMenu,
        military,
        forests
    }

    public enum GameAudio
    {
        none,
        footsteps,
        gunshot,
        spotted,
        uiClick,
        flagCollect
    }

    private Music currentMusic;

    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource gameVolumeSource;
    private float gameVolume = 1f;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        DontDestroyOnLoad(gameObject);
        if (PlayerPrefs.HasKey(MUSIC_SAVE))
        {
            musicSource.volume = PlayerPrefs.GetFloat(MUSIC_SAVE);
        }
    }

    public void ChangeMusicSource(Music music)
    {
        if (currentMusic == music) return;

        switch (music)
        {
            case Music.mainMenu:
                musicSource.clip = audioSourceSO.menuMusic;
                break;
            case Music.military:
                musicSource.clip = audioSourceSO.militaryMusic;
                break;
            case Music.forests:
                musicSource.clip = audioSourceSO.forestsMusic;
                break;
            case Music.none:
                musicSource.clip = null;
                break;
        }

        currentMusic = music;

        musicSource.Play();
    }

    public void PlayGameVolume(GameAudio gameAudio, Vector3 pos)
    {
        switch (gameAudio)
        {
            case GameAudio.footsteps:
                AudioSource.PlayClipAtPoint(audioSourceSO.footsteps,pos,gameVolume);
                break;
            case GameAudio.gunshot:
                AudioSource.PlayClipAtPoint(audioSourceSO.gunShot,pos,gameVolume);
                break;
            case GameAudio.spotted:
                AudioSource.PlayClipAtPoint(audioSourceSO.spottedFX,pos,gameVolume);
                break;
            case GameAudio.uiClick:
                gameVolumeSource.PlayOneShot(audioSourceSO.uiBtnAudio);
                break;
            case GameAudio.flagCollect:
                gameVolumeSource.PlayOneShot(audioSourceSO.flagCollect);
                break;
        }
    }

    public void PauseMusic()
    {
        musicSource.Pause();
    }

    public void ResumeMusic()
    {
        musicSource.UnPause();
    }

    public void SetMusicVolume(float volume)
    {
        musicSource.volume = volume;
        PlayerPrefs.SetFloat(MUSIC_SAVE, volume);
        PlayerPrefs.Save();
    }

    public void SetGameplayVolume(float volume)
    {
        gameVolume = volume;
        gameVolumeSource.volume = volume;
        PlayerPrefs.SetFloat(GAME_VOLUME_SAVE, volume);
        PlayerPrefs.Save();
    }

    public float GetMusicVolume() => musicSource.volume;
    public float GetGameplayVolume() => gameVolume;

    public void ResetMusic()
    {
        currentMusic = Music.none;
    }
}
