using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.EventSystems.EventTrigger;

public class Bullet : MonoBehaviour // Nama kelas diubah untuk kejelasan
{
    //Bullet Damage
    [SerializeField] private float bulletDamage = 50f;
    public float bulletTravelDistance = 10f;
    public Weapon weapon;
    public float traveledDistance;
    private Vector3 bulletStartPosition;

    [SerializeField] private bool isBulletFromPlayer;

    private void Start()
    {
        bulletStartPosition = transform.position;
    }

    private void Update()
    {
        traveledDistance = Vector3.Distance(bulletStartPosition, transform.position);

        if (traveledDistance >= bulletTravelDistance)
        {
            Destroy(gameObject);
        }
    }

    // Menggunakan OnCollisionEnter2D untuk fisika 2D
    private void OnCollisionEnter2D(Collision2D other)
    {
        // Debugging untuk melihat apa yang ditabrak peluru
        Debug.Log("Peluru menabrak: " + other.gameObject.name + " dengan tag: " + other.gameObject.tag);

        if (other.gameObject.CompareTag("Enemy"))
        {
            // Coba dapatkan komponen "Musuh"
            Musuh musuhBiasa = other.gameObject.GetComponent<Musuh>();
            if (musuhBiasa != null)
            {
                musuhBiasa.TakeDamage(bulletDamage);
                Destroy(gameObject); // Hancurkan peluru
                return; // Keluar dari method agar tidak cek lagi
            }

            // Jika bukan musuh biasa, coba cek apakah itu "MusuhPengejar"
            MusuhPengejar musuhPengejar = other.gameObject.GetComponent<MusuhPengejar>();
            if (musuhPengejar != null)
            {
                musuhPengejar.TakeDamage(bulletDamage);
                Destroy(gameObject); // Hancurkan peluru
            }

            MusuhNembak musuhNembak = other.gameObject.GetComponent<MusuhNembak>();
            if (musuhNembak != null)
            {
                musuhNembak.TakeDamage(bulletDamage);
                Destroy(gameObject); // Hancurkan peluru dan hentikan proses
                return;
            }
            Destroy(gameObject);
        }
        else if (other.gameObject.CompareTag("Player"))
        {
            if (!isBulletFromPlayer)
            {
                Player player = other.gameObject.GetComponent<Player>();
                if (player != null)
                {
                    player.TakeDamage(bulletDamage);
                }
                Destroy(gameObject);
            }
        }
        else
        {
            // Hancurkan peluru jika menabrak objek lain (seperti dinding)
            // Jangan hancurkan jika menabrak peluru lain atau objek non-solid
            if (!other.gameObject.CompareTag("Bullet"))
            {
                Destroy(gameObject);
            }
        }
    }

    public void SetBulletDamage(float bulletNewDamage)
    {
        bulletDamage = bulletNewDamage;
    }

    public void setBulletTravelDistance(float newBulletTravelDistance)
    {
        bulletTravelDistance = newBulletTravelDistance;
    }
    public void setIsBulletFromPlayer(bool isFromPlayer)
    {
        isBulletFromPlayer = isFromPlayer;
    }
}