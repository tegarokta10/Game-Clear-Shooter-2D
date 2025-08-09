using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    //Player Class, it has health
    [SerializeField] private float health = 100f;
    private float maxHealth = 100f;
    //public Slider slider;
    //public PlayManager playManager;
    private Animator _animator;
    [SerializeField] private Weapon weapon;
    private Rigidbody2D _rBody;

    [Header("Inventory")][SerializeField] private int playerAmmoRemain;
    [SerializeField] private int playerBadges;

    [Header("Player Record")]
    [SerializeField]
    private float enemyKilled;
    private GameManager gameManager; 


    private void Start()
    {
        _animator = GetComponent<Animator>();
        //setMaxHealth(health);
        maxHealth = health;

        _rBody = GetComponent<Rigidbody2D>();
        //weapon.SetWeaponAmmoRemaining(playerAmmoRemain);
        gameManager = FindObjectOfType<GameManager>();
        if (gameManager != null)
        {
            gameManager.UpdatePlayerHealthUI(health, maxHealth);
            UpdateAmmoDisplay();

        }
    }

    private void Update()
    {
/*        setHealth(health);
        if (health <= 0)
        {
            // 1. Cari GameManager yang aktif di scene ini.
            GameManager gm = FindObjectOfType<GameManager>();

            // 2. Jika ditemukan, perintahkan untuk mengubah state menjadi Kalah.
            if (gm != null)
            {
                gm.UpdateGameState(GameManager.GameState.Lose);
            }

            // 3. Hancurkan GameObject player.
            // Sebaiknya ini dilakukan setelah melapor ke GameManager.
            Destroy(gameObject);
        }*/
    }

    public void TakeDamage(float damage)
    {
        health -= damage;
        if (health < 0) health = 0; // Pastikan health tidak minus

        // --- INI ADALAH PERUBAHAN KUNCI ---
        // Setelah health berubah, langsung panggil GameManager untuk update UI!
        if (gameManager != null)
        {
            gameManager.UpdatePlayerHealthUI(health, maxHealth);
        }
        // ------------------------------------

        if (health <= 0)
        {
            Die();
        }
    }
    private void Die()
    {
        // Panggil GameManager untuk mengubah state menjadi Kalah
        if (gameManager != null)
        {
            gameManager.UpdateGameState(GameManager.GameState.Lose);
        }

        // Non-aktifkan player, lebih aman daripada Destroy()
        gameObject.SetActive(false);
    }

    public void setMaxHealth(float health)
    {
        //slider.maxValue = health;
        //slider.value = health;
    }

    public float GetMaxHealth()
    {
        return maxHealth;
    }

    public void setHealth(float health)
    {
        //slider.value = health;
    }
    public float GetCurrentHealth()
    {
        return health;
    }

    /*private void HandleDialogue(TextAsset dialogueFile)
    {
        _animator.SetFloat("PlayerSpeed", 0);
        DialogueManager.GetInstance().StartDialogue(dialogueFile);
    }*/

    /*    public Weapon GetWeapon()
        {
            return weapon;
        }

        public void SetWeapon(Weapon weapon)
        {
            this.weapon = weapon;
        }*/

    public void SetWeaponAmmo(int ammo)
    {
        weapon.SetWeaponAmmo(ammo);
    }
    public void UpdateAmmoDisplay()
    {
        if (gameManager != null && weapon != null)
        {
            gameManager.UpdateAmmoUI(weapon.weaponCurrentAmmo, playerAmmoRemain);
        }
    }

    public void IncreasePlayerAmmo(int ammo)
    {
        playerAmmoRemain += ammo;
        //weapon.SetWeaponAmmoRemaining(playerAmmoRemain);
        UpdateAmmoDisplay();
    }

/*    public void DecreasePlayerAmmo(int ammo)
    {
        playerAmmoRemain -= ammo;
        weapon.SetWeaponAmmoRemaining(playerAmmoRemain);
    }*/

    public int GetPlayerAmmoRemain()
    {
        return playerAmmoRemain;
    }

    /*    public void PlayerReloadWeapon()
        {
            int ammoToDecrease;
            if (playerAmmoRemain <= weapon.weaponAmmo && weapon.weaponCurrentAmmo < weapon.weaponAmmo)
            {
                weapon.weaponCurrentAmmo += playerAmmoRemain;
                playerAmmoRemain = 0;
            }
            else
            {
                ammoToDecrease = weapon.weaponAmmo - weapon.weaponCurrentAmmo;
                DecreasePlayerAmmo(ammoToDecrease);
                weapon.weaponCurrentAmmo = weapon.weaponAmmo;
            }

            if (playerAmmoRemain <= 0)
            {
                playerAmmoRemain = 0;
            }
        }*/
    public void PlayerReloadWeapon()
    {
        if (weapon == null) return;

        int bulletsNeeded = weapon.weaponAmmo - weapon.weaponCurrentAmmo;
        if (bulletsNeeded <= 0) return;

        int bulletsToTake = Mathf.Min(bulletsNeeded, playerAmmoRemain);
        if (bulletsToTake <= 0) return;

        // Kurangi cadangan
        playerAmmoRemain -= bulletsToTake;

        // Tambahkan ke klip
        weapon.weaponCurrentAmmo += bulletsToTake;

        // Setelah semua perhitungan selesai, panggil update UI
        UpdateAmmoDisplay();
    }

    public void IncreasePlayerBadges(int badge)
    {
        playerBadges += badge;
    }

    public int GetPlayerBadges()
    {
        return playerBadges;
    }

    public void IncreasePlayerKills()
    {
        enemyKilled++;
    }

    public float GetPlayerKills()
    {
        return enemyKilled;
    }

    public void ResetPlayerKills()
    {
        enemyKilled = 0;
    }
}