using UnityEngine;

public class Musuh : MonoBehaviour
{
    [Header("Stats")]
    [Tooltip("Jumlah nyawa awal musuh")]
    public float health = 100f;
    [Tooltip("Skor yang didapat pemain saat mengalahkan musuh ini")]
    public int scoreValue = 10;
    private Rigidbody2D rb;

    private void Awake()
    {
        // Ambil komponen Rigidbody saat game dimulai
        rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        // Paksa rotasi agar selalu 0
        rb.rotation = 0f;
    }

    // Method ini akan dipanggil oleh skrip Bullet
    public void TakeDamage(float damage)
    {
        health -= damage;

        if (health <= 0)
        {
            Die();
        }
    }

    private void Die()
    {

        // SEKARANG MEMANGGIL GAMEMANAGER SECARA LANGSUNG
        GameManager gm = FindObjectOfType<GameManager>(); // Cari GameManager di scene
        if (gm != null)
        {
            // 1. Laporkan bahwa musuh ini telah kalah
            gm.EnemyDefeated();

            // 2. Tambahkan skor
            gm.AddScore(scoreValue);
        }
        else
        {
            Debug.LogWarning("GameManager tidak ditemukan di scene!");
        }

        // 3. Hancurkan GameObject musuh
        Destroy(gameObject);
    }
}