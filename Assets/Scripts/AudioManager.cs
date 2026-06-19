using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Музыка — слои комбо")]
    public AudioClip musicLayer1;
    public AudioClip musicLayer2;
    public AudioClip musicLayer3;
    public AudioClip musicLayer4;

    [Header("Звуки")]
    public AudioClip tapGood;
    public AudioClip tapBad;
    public AudioClip ambient;

    [Header("Настройки")]
    public float musicVolume = 0.8f;
    public float sfxVolume = 1f;
    public float ambientVolume = 0.4f;

    private AudioSource _musicSource;
    private AudioSource _sfxSource;
    private AudioSource _ambientSource;

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        // Создаём три AudioSource
        _musicSource = gameObject.AddComponent<AudioSource>();
        _musicSource.loop = true;
        _musicSource.volume = musicVolume;

        _sfxSource = gameObject.AddComponent<AudioSource>();
        _sfxSource.loop = false;
        _sfxSource.volume = sfxVolume;

        _ambientSource = gameObject.AddComponent<AudioSource>();
        _ambientSource.loop = true;
        _ambientSource.volume = ambientVolume;
    }

    void Start()
    {
        // Запускаем эмбиент и первый слой музыки
        PlayAmbient();
        PlayMusicLayer(1);
    }

    public void PlayMusicLayer(int combo)
    {
        AudioClip clip = combo switch
        {
            >= 20 => musicLayer4,
            >= 10 => musicLayer3,
            >= 5 => musicLayer2,
            _ => musicLayer1
        };

        if (_musicSource.clip == clip) return;

        _musicSource.clip = clip;
        _musicSource.Play();
    }

    public void PlayTapGood()
    {
        _sfxSource.PlayOneShot(tapGood, sfxVolume);
        // Обновляем музыку по комбо
        if (RhythmManager.Instance != null)
            PlayMusicLayer(RhythmManager.Instance.combo);
    }

    public void PlayTapBad()
    {
        _sfxSource.PlayOneShot(tapBad, sfxVolume);
        PlayMusicLayer(0);
    }

    void PlayAmbient()
    {
        _ambientSource.clip = ambient;
        _ambientSource.Play();
    }
}