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
    public void MulaiGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("level1");
    }

    // Pastikan "level2" di sini huruf L nya KECIL sesuai nama filemu
        public void PindahKelevel2()
    {
        Debug.Log("SAYAAAA DIKLIIIIK!"); // Pesan ini akan muncul di Console
        Time.timeScale = 1f; 
        SceneManager.LoadScene("level2");
    }

    public void KeMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu_Pro");
    }

    public void KeluarGame()
    {
        Application.Quit();
    }
}