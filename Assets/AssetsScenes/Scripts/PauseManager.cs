// using UnityEngine;
// using UnityEngine.SceneManagement; // Penting untuk pindah scene

// public class PauseManager : MonoBehaviour
// {
//     [Header("Hubungkan Objek PausePanel di Sini")]
//     public GameObject pausePanel;

//     private void Start()
//     {
//         // Pastikan saat mulai balapan, panel mati dan waktu jalan normal
//         if (pausePanel != null) pausePanel.SetActive(false);
//         Time.timeScale = 1f;
//     }

//     // 1. FUNGSI UNTUK TOMBOL PAUSE (DI POJOK LAYAR)
//     public void PauseGame()
//     {
//         pausePanel.SetActive(true); // Memunculkan Panel
//         Time.timeScale = 0f;        // Menghentikan game (mobil & timer kaku)
//     }

//     // 2. FUNGSI UNTUK TOMBOL CLOSE (RESUME)
//     public void ResumeGame()
//     {
//         pausePanel.SetActive(false); // Menutup Panel
//         Time.timeScale = 1f;         // Menjalankan kembali game & timer
//     }

//     // 3. FUNGSI UNTUK TOMBOL RESTART (MENGULANG)
//     public void RestartGame()
//     {
//         Time.timeScale = 1f; // WAJIB: normalkan waktu dulu sebelum restart
//         // Mengambil nama scene yang sekarang lalu dimuat ulang
//         SceneManager.LoadScene(SceneManager.GetActiveScene().name);
//     }

//     // 4. FUNGSI UNTUK TOMBOL EXIT (KE MENU UTAMA)
//     public void ExitToMenu()
//     {
//         Time.timeScale = 1f; // Kembalikan waktu normal
//         // Ganti "MainMenu_Pro" sesuai nama scene menu utama kamu
//         SceneManager.LoadScene("MainMenu_Pro");
//     }
// }

using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI; 

public class PauseManager : MonoBehaviour
{
    [Header("Hubungkan Objek PausePanel di Sini")]
    public GameObject pausePanel;

    [Header("Pengaturan Audio")]
    public Image audioButtonImage; // Tarik objek Button_Audio ke sini
    public Sprite spriteOn;        // Gambar speaker biasa
    public Sprite spriteOff;       // Gambar speaker disilang
    
    private bool isMuted = false;

    private void Start()
    {
        // Pastikan saat mulai balapan, panel mati dan waktu jalan normal
        if (pausePanel != null) pausePanel.SetActive(false);
        Time.timeScale = 1f;

        // Default suara nyala saat mulai
        AudioListener.volume = 1f; 
    }

    // --- FITUR AUDIO ---
    public void ToggleAudio()
    {
        isMuted = !isMuted;

        if (isMuted)
        {
            AudioListener.volume = 0f; // Matikan Suara Global
            if (audioButtonImage != null) audioButtonImage.sprite = spriteOff;
            Debug.Log("Audio Muted");
        }
        else
        {
            AudioListener.volume = 1f; // Nyalakan Suara Global
            if (audioButtonImage != null) audioButtonImage.sprite = spriteOn;
            Debug.Log("Audio Unmuted");
        }
    }

    // --- KONTROL GAME ---
    public void PauseGame()
    {
        if (pausePanel != null) pausePanel.SetActive(true);
        Time.timeScale = 0f; // Game Berhenti
    }

    public void ResumeGame()
    {
        if (pausePanel != null) pausePanel.SetActive(false);
        Time.timeScale = 1f; // Game Jalan Lagi
    }

    public void RestartGame()
    {
        Time.timeScale = 1f; // WAJIB normalkan waktu sebelum reload
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ExitToMenu()
    {
        Time.timeScale = 1f; 
        
        // PENTING: Set pengingat agar pas sampai di Main Menu, panel pilih level langsung terbuka
        SceneLoad.harusBukaPilihLevel = true; 

        SceneManager.LoadScene("MainMenu_Pro");
    }
}