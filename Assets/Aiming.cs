using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Aiming : MonoBehaviour
{
    //public float zDistance;
    //public GameObject playerGameObject;
    public Transform targetTransform;
    private Vector3 mousePosition;

    private Camera mainCamera;


    // Use this for initialization
    void Start()
    {
        mainCamera = Camera.main;
    }

    // Update is called once per frame
    void Update()
    {
        //if (DialogueManager.GetInstance().IsDialogueIsPlaying)
        //{
        //    return;
        //}

        // 1. Dapatkan posisi mouse di layar (dalam piksel)
        // dan ubah menjadi posisi di dunia game (world space).
        mousePosition = mainCamera.ScreenToWorldPoint(Input.mousePosition);

        // 2. Hitung arah dari objek ini (misal: pemain/senjata) ke posisi mouse.
        // Kita kurangi posisi mouse dengan posisi objek.
        Vector3 direction = mousePosition - transform.position;

        // 3. Hitung sudut dari vektor arah yang didapat.
        // Mathf.Atan2 mengembalikan sudut dalam radian, lalu kita konversi ke derajat.
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        // 4. Buat rotasi baru yang hanya memutar sumbu Z sebesar sudut yang dihitung.
        // Quaternion.Euler(0, 0, angle) sangat cocok untuk game 2D.
        transform.rotation = Quaternion.Euler(0, 0, angle);
    }

    private void OnAnimatorIK()
    {
    }
}