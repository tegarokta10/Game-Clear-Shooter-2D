// File: BulletMusuh.cs
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class BulletMusuh : MonoBehaviour
{
    private float damage;

    // Method untuk mengatur damage peluru dari skrip WeaponMusuh
    public void SetDamage(float newDamage)
    {
        damage = newDamage;
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        // Cek jika menabrak pemain
        if (other.gameObject.CompareTag("Player"))
        {
            // Berikan damage ke pemain
            Player player = other.gameObject.GetComponent<Player>(); // Asumsi ada skrip Player dengan method TakeDamage
            if (player != null)
            {
                player.TakeDamage(damage);
            }
            // Hancurkan peluru setelah mengenai pemain
            Destroy(gameObject);
        }
        // Cek jika menabrak musuh lain atau trigger, jangan hancur
        else if (other.gameObject.CompareTag("Enemy") || other.collider.isTrigger)
        {
            // Abaikan tabrakan ini agar tidak terjadi "friendly fire"
            // atau hancur karena trigger
            return;
        }
        else
        {
            // Hancurkan peluru jika menabrak objek lain (misalnya dinding/tanah)
            Destroy(gameObject);
        }
    }
}