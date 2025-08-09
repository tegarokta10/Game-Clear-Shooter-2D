using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public PlayerMovement movement;
    public Weapon weapon;
    public Player player;

    private void Start()
    {
        movement = GetComponent<PlayerMovement>();
        player = GetComponent<Player>();
    }

    void Update()
    {

        Debug.Log("TEMBAK! Mencoba memutar SFX.");

        if (Input.GetMouseButton(0) && weapon.CanShoot() && weapon.weaponCurrentAmmo > 0)
        {
            player.UpdateAmmoDisplay();
            weapon.Shoot(1);
            // Panggil AudioManager dan putar SFX yang sudah disiapkan
            if (AudioManager.Instance != null && AudioManager.Instance.shootSound != null)
            {
                AudioManager.Instance.PlaySFX(AudioManager.Instance.shootSound);
            }
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            movement.Jump();
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            if (player.GetPlayerAmmoRemain() <= 0)
            {
                return;
            }
            else
            {
                player.PlayerReloadWeapon();
            }
        }
    }
}