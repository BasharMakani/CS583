using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    [Header("SFX")]                                         //Audio effects
    [SerializeField] private AudioClip attackSound;
    [SerializeField] private AudioClip dashAttackSound;
    [SerializeField] private AudioClip kunaiSound;
    [SerializeField] private AudioClip takeDamageSound_Player;
    [SerializeField] private AudioClip takeDamageSound_Enemy;
    [SerializeField] private AudioClip takeDamageSound_Boss;
    [SerializeField] private AudioClip takeDamageSound_Portal;

    [Header("Music")]
    [SerializeField] private AudioClip music_MainGame;
    [SerializeField] private AudioClip music_Boss;
    [SerializeField] private AudioClip music_Menu;

    [Header("SFX Volume Levels")]                           //Volume for audio effects
    [SerializeField, Range(0f, 1f)] private float attackVolume = 0.7f;
    [SerializeField, Range(0f, 1f)] private float dashAttackVolume = 0.8f;
    [SerializeField, Range(0f, 1f)] private float kunaiVolume = 0.6f;
    [SerializeField, Range(0f, 1f)] private float playerDamageVolume = 0.8f;
    [SerializeField, Range(0f, 1f)] private float enemyDamageVolume = 0.7f;
    [SerializeField, Range(0f, 1f)] private float bossDamageVolume = 1f;
    [SerializeField, Range(0f, 1f)] private float portalDamageVolume = 0.6f;

    [Header("Music Volume Levels")]
    [SerializeField, Range(0f, 1f)] private float mainGameMusicVolume = 0.7f;
    [SerializeField, Range(0f, 1f)] private float bossMusicVolume = 0.8f;
    [SerializeField, Range(0f, 1f)] private float menuMusicVolume = 0.5f;
                                                                            //Audio Source
    private AudioSource sfxSource;
    private AudioSource musicSource;

    private void Awake()                                //ensures only one instance of audio manager is running aquires the audio sources disables sound effects looping                         
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        AudioSource[] sources = GetComponents<AudioSource>();
        if (sources.Length >= 2)
        {
            sfxSource = sources[0];
            musicSource = sources[1];
        }
        else
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
            musicSource = gameObject.AddComponent<AudioSource>();
        }

        sfxSource.loop = false;
        musicSource.loop = true;
        musicSource.volume = 0.6f;
    }

    //Sound affects + Volume
    public void PlayAttack()
    {
        PlaySFX(attackSound, attackVolume);
    }

    public void PlayDashAttack()
    {
        PlaySFX(dashAttackSound, dashAttackVolume);
    }

    public void PlayKunai()
    {
        PlaySFX(kunaiSound, kunaiVolume);
    }

    public void PlayPlayerDamage()
    {
        PlaySFX(takeDamageSound_Player, playerDamageVolume);
    }

    public void PlayEnemyDamage()
    {
        PlaySFX(takeDamageSound_Enemy, enemyDamageVolume);
    }

    public void PlayBossDamage()
    {
        PlaySFX(takeDamageSound_Boss, bossDamageVolume);
    }

    public void PlayPortalDamage()
    {
        PlaySFX(takeDamageSound_Portal, portalDamageVolume);
    }

    public void PlayMainGameMusic()
    {
        PlayMusic(music_MainGame, mainGameMusicVolume);
    }

    public void PlayBossMusic()
    {
        PlayMusic(music_Boss, bossMusicVolume);
    }

    public void PlayMenuMusic()
    {
        PlayMusic(music_Menu, menuMusicVolume);
    }
    //Switching background music
    private void PlayMusic(AudioClip clip, float volume = 1f)
    {
        if (clip == null) return;
        if (musicSource.clip == clip) return;

        musicSource.clip = clip;
        musicSource.volume = volume;
        musicSource.Play();
    }
    //Switching sound effects
    private void PlaySFX(AudioClip clip, float volume = 1f)
    {
    if (clip == null) return;
    sfxSource.PlayOneShot(clip, volume);
    }
}
