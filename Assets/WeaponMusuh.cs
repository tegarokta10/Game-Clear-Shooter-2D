// File: WeaponMusuh.cs
using UnityEngine;

public class WeaponMusuh : MonoBehaviour
{
    [Header("Referensi Peluru")]
    [Tooltip("Prefab dari peluru yang akan ditembakkan")]
    public GameObject bulletPrefab;
    [Tooltip("Titik di mana peluru akan muncul")]
    public Transform bulletSpawnPoint;

    [Header("Statistik Senjata")]
    [Tooltip("Peluru per menit (mengontrol kecepatan tembak)")]
    public float weaponRPM = 120f;
    [Tooltip("Kecepatan gerak peluru")]
    public float bulletSpeed = 8f;
    [Tooltip("Kerusakan yang dihasilkan setiap peluru")]
    public float bulletDamage = 10f;

    private float timePerShot;
    private float nextFireTime = 0.0f;

    void Start()
    {
        // Hitung waktu jeda antar tembakan berdasarkan RPM
        timePerShot = 60f / weaponRPM;
    }

    // Method untuk mengecek apakah senjata bisa menembak (cooldown selesai)
    public bool CanShoot()
    {
        return Time.time > nextFireTime;
    }

    // Method untuk menembakkan peluru
    public void Shoot(int direction)
    {
        // Atur ulang cooldown
        nextFireTime = Time.time + timePerShot;

        // Buat instance peluru dari prefab
        GameObject bulletObject = Instantiate(bulletPrefab, bulletSpawnPoint.position, bulletSpawnPoint.rotation);

        // Atur properti peluru
        BulletMusuh bullet = bulletObject.GetComponent<BulletMusuh>();
        if (bullet != null)
        {
            bullet.SetDamage(bulletDamage);
        }

        // Beri kecepatan pada peluru
        Rigidbody2D bulletRb = bulletObject.GetComponent<Rigidbody2D>();
        if (bulletRb != null)
        {
            // Gerakkan peluru ke arah yang ditentukan (kanan atau kiri)
            bulletRb.linearVelocity = new Vector2(bulletSpeed * direction, 0);
        }
    }
}