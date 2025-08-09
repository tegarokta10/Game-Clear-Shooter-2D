using UnityEngine;

public class MusuhPengejar : MonoBehaviour
{
    [Header("Stats")]
    [Tooltip("Jumlah nyawa awal musuh")]
    public float health = 100f;
    [Tooltip("Skor yang didapat pemain saat mengalahkan musuh ini")]
    public int scoreValue = 10;
    [Tooltip("Kecepatan gerak musuh")]
    public float moveSpeed = 3f;

    [Header("Komponen & Referensi")]
    private Rigidbody2D rb;
    private Transform player; // Untuk menyimpan referensi ke transform pemain
    private Animator animator; // Untuk mengontrol animasi

    private void Awake()
    {
        // Ambil komponen-komponen yang dibutuhkan
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        // Cari GameObject pemain berdasarkan tag "Player"
        GameObject playerObject = GameObject.FindGameObjectWithTag("Detect");
        if (playerObject != null)
        {
            player = playerObject.transform;
        }
        else
        {
            Debug.LogWarning("Objek dengan tag 'Detect' tidak ditemukan!");
        }
    }

    private void FixedUpdate()
    {
        // Paksa rotasi agar selalu 0 (menghadap ke depan)
        rb.rotation = 0f;

        // Jika pemain ditemukan, kejar pemain
        if (player != null)
        {
            // Hitung arah ke pemain
            Vector2 direction = (player.position - transform.position).normalized;

            // Gerakkan musuh ke arah pemain
            rb.linearVelocity = new Vector2(direction.x * moveSpeed, rb.linearVelocity.y);

            // Atur animasi dan hadap musuh
            UpdateAnimationAndDirection(direction.x);
        }
    }

    private void UpdateAnimationAndDirection(float directionX)
    {
        // Atur parameter "IsRunning" di Animator
        // Nilai absolut dari directionX akan lebih dari 0 jika ada pergerakan horizontal
        animator.SetBool("IsRunning", Mathf.Abs(directionX) > 0.01f);

        // Balikkan sprite musuh agar menghadap ke arah pemain
        if (directionX > 0)
        {
            // Menghadap ke kanan
            transform.localScale = new Vector3(1, 1, 1);
        }
        else if (directionX < 0)
        {
            // Menghadap ke kiri
            transform.localScale = new Vector3(-1, 1, 1);
        }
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
        // Memanggil GameManager secara langsung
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