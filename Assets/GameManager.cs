using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using TMPro;

// GameManager sekarang adalah komponen biasa, bukan Singleton
public class GameManager : MonoBehaviour
{
    // State management tetap ada di sini
    public enum GameState { Playing, Win, Lose }
    public GameState currentState;

    [Header("UI Panels & Texts")]
    public GameObject winPanel;
    public GameObject losePanel;
    public GameObject hudPanel;
    public TextMeshProUGUI scoreText;
    [Tooltip("Seret UI TextMeshPro untuk health pemain ke sini")]
    public TextMeshProUGUI playerHealthText;
    [Tooltip("Seret UI TextMeshPro untuk sisa amunisi pemain ke sini")]
    public TextMeshProUGUI playerAmmoText;

    [Header("Game Logic")]
    private int score = 0;
    private int totalEnemies; // Tugas LevelManager sekarang ada di sini

    private Player player;

    // Start dijalankan saat scene game dimuat
    private void Start()
    {
        if (winPanel != null) winPanel.SetActive(false);
        if (losePanel != null) losePanel.SetActive(false);

        player = FindObjectOfType<Player>();
        if (player == null)
        {
            Debug.LogError("FATAL: GameManager tidak dapat menemukan Player di scene!");
        }
        UpdateGameState(GameState.Playing);

        // Menghitung musuh (logika dari LevelManager)
        totalEnemies = GameObject.FindGameObjectsWithTag("Enemy").Length;
        Debug.Log("Jumlah musuh di level ini: " + totalEnemies);

        if (totalEnemies == 0)
        {
            Debug.LogWarning("Tidak ada musuh ditemukan, langsung menang.");
            CheckWinCondition();
        }

        UpdateScoreUI();
        if (player != null && playerHealthText != null)
        {
            // Update UI Health untuk pertama kali saat game dimulai
            UpdatePlayerHealthUI(player.GetCurrentHealth(), player.GetMaxHealth());
        }
    }

    private void Update()
    {
        //if (hudPanel != null)
        //{
        //    hudPanel.SetActive(true);
        //    //Debug.Log("Memaksa HUDPanel untuk aktif SEKARANG!");
        //}
        //else
        //{
        //    Debug.LogError("Referensi hudPanel di GameManager KOSONG!");
        //}

        //// Inisialisasi level
        //UpdateGameState(GameState.Playing);
        //// Cek apakah referensi player sudah terhubung
        //if (player != null)
        //{
        //    // Gunakan method getter yang sudah kita buat di Player.cs
        //    float currentPlayerHealth = player.GetCurrentHealth();

        //    // Tampilkan di console untuk debugging
        //    // (Anda bisa hapus baris ini setelah yakin berfungsi)
        //    Debug.Log("Current Player Health: " + currentPlayerHealth);
        //}
    }

    public void UpdateGameState(GameState newState)
    {
        currentState = newState;

        if (hudPanel != null)
        {
            hudPanel.SetActive(newState == GameState.Playing);
        }

        if (newState == GameState.Playing)
        {
            Time.timeScale = 1f;
        }
        else if (newState == GameState.Win)
        {
            StartCoroutine(ShowEndPanel(winPanel, 0.5f));
        }
        else if (newState == GameState.Lose)
        {
            StartCoroutine(ShowEndPanel(losePanel, 0.5f));
        }
    }

    private IEnumerator ShowEndPanel(GameObject panelToShow, float delay)
    {
        // Tunggu beberapa saat. Ini memberikan efek dramatis.
        yield return new WaitForSecondsRealtime(delay);

        // Sekarang tampilkan panelnya
        panelToShow.SetActive(true);

        // Sembunyikan HUD jika perlu
        if (hudPanel != null)
        {
            hudPanel.SetActive(false);
        }

        // DAN BARU BEKUKAN WAKTU SETELAH PANEL MUNCUL
        Time.timeScale = 0f;
    }
    public void EnemyDefeated()
    {
        totalEnemies--;
        CheckWinCondition();
    }

    private void CheckWinCondition()
    {
        if (totalEnemies <= 0)
        {
            Debug.Log("Semua musuh kalah! Menang!");
            UpdateGameState(GameState.Win);
        }
    }

    public void AddScore(int amount)
    {
        score += amount;
        UpdateScoreUI();
    }
    public void UpdateAmmoUI(int currentClipAmmo, int reserveAmmo)
    {
        if (playerAmmoText != null)
        {
            // Menggunakan nama "Ammo" sesuai permintaan Anda
            playerAmmoText.text = "Ammo: " + currentClipAmmo + " / " + reserveAmmo;
        }
    }
    private void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }
    }
        public void UpdatePlayerHealthUI(float currentHealth, float maxHealth)
    {
        if (playerHealthText != null)
        {
            // Format teks menjadi "Health: 100 / 100"
            playerHealthText.text = "Health: " + currentHealth + " / " + maxHealth;
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f; // Pastikan waktu kembali normal sebelum load scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void GoToMainMenu()
    {
        Time.timeScale = 1f;

        // Panggil fungsi GoToMainMenu() dari AudioManager, BUKAN Singleton
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.GoToMainMenu();
        }
        else
        {
            // Fallback jika AudioManager tidak ditemukan
            Debug.LogError("AudioManager instance tidak ditemukan! Memuat Main Menu secara manual.");
            SceneManager.LoadScene("Main menu");
        }
    }
}