// using UnityEngine;
// using UnityEngine.SceneManagement;

// public class SceneLoad : MonoBehaviour
// {
//     // Fungsi untuk pindah ke Level 1 (biasanya dari Main Menu)
//     public void MulaiGame()
//     {
//         Time.timeScale = 1f; // Pastikan waktu normal
//         SceneManager.LoadScene("level1");
//     }

//     // FUNGSI BARU: Untuk tombol LANJUT ke Level 2
//     public void PindahKelevel2()
//     {
//         Time.timeScale = 1f; // WAJIB: Agar di Level 2 game tidak beku/diam
//         // Pastikan nama di bawah ini sama persis dengan nama file Scene Level 2 kamu
//         SceneManager.LoadScene("level2"); 
//     }

//     // Fungsi untuk kembali ke Main Menu (bisa dipakai di tombol Exit saat Pause)
//     public void KeMainMenu()
//     {
//         Time.timeScale = 1f;
//         SceneManager.LoadScene("MainMenu_Pro"); // Sesuaikan nama scene menu kamu
//     }

//     // Fungsi untuk keluar dari aplikasi/HP
//     public void KeluarGame()
//     {
//         Debug.Log("Tombol Exit Diklik! Keluar dari aplikasi..."); 
//         Application.Quit(); 
//     }
// }

using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoad : MonoBehaviour
{
    public GameObject levelSelectPanel;

    // Variabel statis untuk pengingat
    public static bool harusBukaPilihLevel = false;

    private void Start()
    {
        // Jika baru balik dari finish, otomatis buka panel pilih level
        if (harusBukaPilihLevel == true)
        {
            if (levelSelectPanel != null) 
            {
                levelSelectPanel.SetActive(true);
            }
            harusBukaPilihLevel = false; // Reset
        }
    }

    public void Bukalevel1()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("level1");
    }

    public void Bukalevel2()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("level2");
    }

    public void TampilkanPilihLevel(bool status)
    {
        if(levelSelectPanel != null) levelSelectPanel.SetActive(status);
    }

    public void KeluarGame()
    {
        Application.Quit();
        Debug.Log("Keluar Game");
    }
}