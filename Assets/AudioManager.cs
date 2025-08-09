using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    public AudioSource musicSource;
    public AudioSource sfxSource;

    [Header("Audio Clips")]
    public AudioClip shootSound;
    public AudioClip mainMenuMusic;
    public AudioClip gameplayMusic;

    [Header("Scene Settings")]
    public string mainMenuSceneName = "Main Menu";
    public string gameplaySceneName = "Gameplay";

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // --- LOGIKA UTAMA ADA DI SINI ---
    // Method ini akan dipanggil otomatis setiap scene dimuat
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Cek nama scene dan putar atau hentikan musik yang sesuai
        if (scene.name == mainMenuSceneName)
        {
            // Jika ini scene Main Menu, putar musik Main Menu.
            PlayMusic(mainMenuMusic);
        }
        else if (scene.name == gameplaySceneName)
        {
            // Jika ini scene Gameplay, putar musik Gameplay.
            // Method PlayMusic secara otomatis akan menghentikan musik Main Menu.
            PlayMusic(gameplayMusic);
        }
        else
        {
            // JIKA BUKAN KEDUANYA:
            // Ini adalah catch-all. Jika Anda memuat scene lain (misal "Options" atau "Credits"),
            // musik apa pun yang sedang berjalan akan dihentikan.
            Debug.LogWarning("Scene '" + scene.name + "' tidak memiliki musik khusus. Menghentikan semua musik latar.");
            StopMusic();
        }
    }

    /// <summary>
    /// Memutar klip musik yang diberikan. Akan menghentikan musik yang sedang berjalan terlebih dahulu.
    /// </summary>
    public void PlayMusic(AudioClip musicClip)
    {
        // Validasi untuk mencegah error jika klip tidak di-assign di Inspector
        if (musicClip == null)
        {
            Debug.LogError("AudioClip untuk musik tidak ditemukan (null). Menghentikan musik.");
            StopMusic();
            return;
        }

        // Cek agar tidak memutar ulang musik yang sama yang sudah berjalan
        if (musicSource.clip == musicClip && musicSource.isPlaying)
        {
            return;
        }

        musicSource.Stop();
        musicSource.clip = musicClip;
        musicSource.loop = true;
        musicSource.Play();
    }

    /// <summary>
    /// Secara eksplisit menghentikan musik latar.
    /// </summary>
    public void StopMusic()
    {
        musicSource.Stop();
    }

    public void PlaySFX(AudioClip sfxClip)
    {
        // Validasi untuk SFX
        if (sfxClip == null)
        {
            Debug.LogError("AudioClip untuk SFX tidak ditemukan (null).");
            return;
        }
        sfxSource.PlayOneShot(sfxClip);
    }

    // --- METHOD UNTUK MANAJEMEN SCENE ---
    public void StartGame()
    {
        SceneManager.LoadScene(gameplaySceneName);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }
}