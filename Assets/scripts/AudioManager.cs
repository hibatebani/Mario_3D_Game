using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    [Header("Audio Sources")]
    public AudioSource musicSource;
    public AudioSource sfxSource;

    [Header("Music")]
    public AudioClip beforeStart;

    [Header("Sound Effects")]
    public AudioClip jump;
    public AudioClip loseLife;
    public AudioClip gameOver;
    public AudioClip win;
    public AudioClip startGame;

    void Awake()
    {
        if (instance == null)
        {
            
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        PlayMusic(beforeStart);
    }
    public void PlayMusic(AudioClip clip, bool loop = true)
    {
        musicSource.clip = clip;
        musicSource.loop = loop;
        musicSource.Play();
    }

    public void StopMusic()
    {
        musicSource.Stop();
    }

   
    public void PlaySFX(AudioClip clip)
    {
        sfxSource.PlayOneShot(clip);
    }
}


/*using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    [Header("Music")]
    public AudioSource musicSource;
    public AudioClip beforeStartMusic;

    [Header("Sound Effects")]
    public AudioSource sfxSource;
    public AudioClip jumpSound;
    public AudioClip loseLifeSound;
    public AudioClip gameOverSound;
    public AudioClip winSound;
    public AudioClip startGameSound;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        PlayBeforeStart();
    }

    public void PlayBeforeStart()
    {
        musicSource.clip = beforeStartMusic;
        musicSource.loop = true;
        musicSource.Play();
    }

    public void PlayStartGame()
    {
        musicSource.Stop();
        sfxSource.PlayOneShot(startGameSound);
    }

    public void PlayJump()
    {
        sfxSource.PlayOneShot(jumpSound);
    }

    public void PlayLoseLife()
    {
        sfxSource.PlayOneShot(loseLifeSound);
    }

    public void PlayGameOver()
    {
        sfxSource.PlayOneShot(gameOverSound);
    }

    public void PlayWin()
    {
        sfxSource.PlayOneShot(winSound);
    }
}
*/