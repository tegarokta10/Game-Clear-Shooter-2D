// File: MusuhNembak.cs (Versi Diperbarui dengan Trigger)
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Animator))]
public class MusuhNembak : MonoBehaviour
{
    [Header("Stats Musuh")]
    [Tooltip("Jumlah nyawa awal musuh")]
    public float health = 150f;
    [Tooltip("Skor yang didapat pemain saat mengalahkan musuh ini")]
    public int scoreValue = 25;

    [Header("Komponen & Referensi")]
    [Tooltip("Seret komponen WeaponMusuh dari musuh ini ke sini")]
    public WeaponMusuh weapon; // Referensi ke skrip senjata musuh
    private Transform player;
    private Rigidbody2D rb;
    private Animator animator;
    private bool isFacingRight = true;

    // Variabel baru untuk status deteksi
    private bool isPlayerDetected = false;

    private void Awake()
    {
        // Ambil komponen yang dibutuhkan secara otomatis
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        if (weapon == null)
        {
            weapon = GetComponentInChildren<WeaponMusuh>(); // Coba cari di child object
        }

        // Cari GameObject pemain berdasarkan tag "Player"
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
        {
            player = playerObject.transform;
        }
        else
        {
            Debug.LogError("Objek dengan tag 'Player' tidak ditemukan! MusuhNembak tidak akan berfungsi.");
        }
    }

    private void Update()
    {
        // Jika pemain tidak ada, jangan lakukan apa-apa
        if (player == null) return;

        // Jika pemain sudah terdeteksi di dalam trigger
        if (isPlayerDetected)
        {
            // 1. Hadapkan musuh ke arah pemain
            FacePlayer();


            Debug.Log("Mencoba menembak. Bisakah? " + weapon.CanShoot());

            // 2. Jika senjata siap menembak, tembak!
            if (weapon.CanShoot())
            {
                //animator.SetTrigger("Shoot"); // Picu animasi menembak jika ada
                int direction = isFacingRight ? 1 : -1;
                weapon.Shoot(direction);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Cek apakah yang masuk adalah objek dengan tag "Detect"
        if (other.CompareTag("Detect"))
        {
            Debug.Log("Pemain terdeteksi! Musuh mulai menyerang.");
            isPlayerDetected = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        // Cek apakah yang keluar adalah objek dengan tag "Detect"
        if (other.CompareTag("Detect"))
        {
            Debug.Log("Pemain keluar dari jangkauan. Musuh berhenti menyerang.");
            isPlayerDetected = false;
        }
    }
    // ==========================================================
    // ==========================================================


    private void FacePlayer()
    {
        // Tentukan apakah pemain berada di kanan atau kiri
        if (player.position.x > transform.position.x && !isFacingRight)
        {
            Flip();
        }
        else if (player.position.x < transform.position.x && isFacingRight)
        {
            Flip();
        }
    }

    private void Flip()
    {
        isFacingRight = !isFacingRight;
        Vector3 theScale = transform.localScale;
        theScale.x *= -1;
        transform.localScale = theScale;
    }

    public void TakeDamage(float damage)
    {
        health -= damage;
        //animator.SetTrigger("Hurt");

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