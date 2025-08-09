using UnityEngine;
using UnityEngine.SceneManagement;

public class Singleton : MonoBehaviour
{
    // Instance statis untuk diakses dari mana saja
    public static Singleton Instance { get; private set; }

    [Header("Scene Settings")]
    [Tooltip("Nama scene Main Menu Anda")]
    public string mainMenuSceneName = "Main menu";
    // Ganti "Gameplay" dengan nama scene game Anda jika berbeda
    public string gameplaySceneName = "Gameplay";

    public void StartGame()
    {
        // Fungsi ini hanya memuat scene gameplay
        SceneManager.LoadScene(gameplaySceneName);
    }

    private void Awake()
    {
        // Implementasi Singleton Pattern standar
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Ini adalah fungsi kuncinya
        }
        else
        {
            // Hancurkan duplikat jika sudah ada
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Method publik untuk memuat scene Main Menu.
    /// Ini akan dipanggil oleh tombol UI di panel Menang/Kalah.
    /// </summary>
    public void GoToMainMenu()
    {
        SceneManager.LoadScene(mainMenuSceneName);
    }
}