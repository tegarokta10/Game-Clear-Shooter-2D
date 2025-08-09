using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    //[Header("Movement")] public float moveSpeed;

    //public Transform orientation;

    public Animator playerAnimator;

    private float horizontalInput;
    // verticalInput tidak digunakan untuk pergerakan, jadi bisa diabaikan jika hanya untuk lompat
    // private float verticalInput; 

    private Vector3 moveDirection;
    private Rigidbody2D rb;

    public float speed;

    public bool isJumping;
    public float jumpForce;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        /*        if (DialogueManager.GetInstance().IsDialogueIsPlaying)
                {
                    return;
                }*/

        horizontalInput = Input.GetAxis("Horizontal");
        // verticalInput = Input.GetAxis("Vertical"); // Tidak diperlukan untuk pergerakan horizontal

        // Untuk fisika 2D, lebih umum menggunakan Vector2 untuk arah
        moveDirection = new Vector2(horizontalInput, 0);
        playerAnimator.SetFloat("Run", Mathf.Abs(horizontalInput));

        // Atur rotasi berdasarkan input horizontal
        if (horizontalInput < 0)
        {
            transform.rotation = Quaternion.Euler(0, 180, 0); // Menghadap kiri
        }
        else if (horizontalInput > 0)
        {
            transform.rotation = Quaternion.Euler(0, 0, 0); // Menghadap kanan
        }

        // Menggerakkan posisi secara langsung lebih baik menggunakan Rigidbody2D.velocity
        // Namun, jika Anda tetap ingin menggunakan Translate, pastikan konsisten
        // transform.Translate(moveDirection.normalized * speed * Time.deltaTime, Space.World);

        // Mengecek Input Lompat
        // "Jump" secara default di Unity adalah tombol spasi (Spacebar)
        if (Input.GetButtonDown("Jump"))
        {
            Jump();
        }
    }

    private void FixedUpdate()
    {
        // Pergerakan berbasis fisika sebaiknya dilakukan di FixedUpdate
        // Ini memberikan hasil yang lebih stabil
        rb.linearVelocity = new Vector2(horizontalInput * speed, rb.linearVelocity.y);
    }

    public void Jump()
    {
        if (!isJumping)
        {
            Debug.Log("Jump() method called! Setting isJumping to true.");
            isJumping = true;
            // Gunakan Vector2.up untuk fisika 2D
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            playerAnimator.SetBool("Jump", true);
        }
    }

    // Ganti OnCollisionEnter dengan OnCollisionEnter2D
    private void OnCollisionEnter2D(Collision2D other)
    {
        // Pastikan objek yang ditabrak memiliki tag "Ground"
        if (other.gameObject.CompareTag("Ground"))
        {
            isJumping = false;
            playerAnimator.SetBool("Jump", false);
        }
    }
}