using UnityEngine;
using UnityEngine.UI; // Wajib ditambahkan untuk mengakses komponen Button

// Taruh skrip ini pada GameObject tombol "Start Game" Anda
[RequireComponent(typeof(Button))]
public class MenuBt : MonoBehaviour
{
    private Button myButton;

    void Start()
    {
        // Dapatkan komponen Button pada GameObject yang sama
        myButton = GetComponent<Button>();

        // Pastikan kita tidak memiliki listener yang rusak dari Inspector
        myButton.onClick.RemoveAllListeners();

        // Tambahkan listener baru melalui kode.
        // Ini akan selalu menemukan AudioManager.Instance yang benar dan yang sedang hidup.
        myButton.onClick.AddListener(OnStartButtonClicked);
    }

    void OnStartButtonClicked()
    {
        // Panggil fungsi StartGame() dari satu-satunya AudioManager yang ada
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.StartGame();
        }
        else
        {
            Debug.LogError("FATAL: Tombol Start tidak bisa menemukan AudioManager.Instance!");
        }
    }
}