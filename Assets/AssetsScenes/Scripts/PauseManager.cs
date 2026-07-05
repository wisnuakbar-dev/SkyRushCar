using UnityEngine;
using UnityEngine.SceneManagement; // Penting untuk pindah scene

public class PauseManager : MonoBehaviour
{
    [Header("Hubungkan Objek PausePanel di Sini")]
    public GameObject pausePanel;

    private void Start()
    {
        // Pastikan saat mulai balapan, panel mati dan waktu jalan normal
        if (pausePanel != null) pausePanel.SetActive(false);
        Time.timeScale = 1f;
    }

    // 1. FUNGSI UNTUK TOMBOL PAUSE (DI POJOK LAYAR)
    public void PauseGame()
    {
        pausePanel.SetActive(true); // Memunculkan Panel
        Time.timeScale = 0f;        // Menghentikan game (mobil & timer kaku)
    }

    // 2. FUNGSI UNTUK TOMBOL CLOSE (RESUME)
    public void ResumeGame()
    {
        pausePanel.SetActive(false); // Menutup Panel
        Time.timeScale = 1f;         // Menjalankan kembali game & timer
    }

    // 3. FUNGSI UNTUK TOMBOL RESTART (MENGULANG)
    public void RestartGame()
    {
        Time.timeScale = 1f; // WAJIB: normalkan waktu dulu sebelum restart
        // Mengambil nama scene yang sekarang lalu dimuat ulang
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // 4. FUNGSI UNTUK TOMBOL EXIT (KE MENU UTAMA)
    public void ExitToMenu()
    {
        Time.timeScale = 1f; // Kembalikan waktu normal
        // Ganti "MainMenu_Pro" sesuai nama scene menu utama kamu
        SceneManager.LoadScene("MainMenu_Pro");
    }
}