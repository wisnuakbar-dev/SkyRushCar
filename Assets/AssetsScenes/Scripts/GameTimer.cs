using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement; // Penting untuk pindah level

public class GameTimer : MonoBehaviour
{
    public float timeRemaining = 60f;
    public TextMeshProUGUI timerText;
    public string nextLevelName = "level2"; // Masukkan nama scene level 2 di sini
    
    private bool isFinished = false;
    private bool isGameOver = false;

    void Update()
    {
        if (isFinished || isGameOver) return;

        if (timeRemaining > 0)
        {
            timeRemaining -= Time.deltaTime;
            timerText.text = "Time: " + Mathf.Ceil(timeRemaining).ToString();
        }
        else
        {
            DoGameOver();
        }
    }

    public void Finish()
    {
        if (!isGameOver && !isFinished)
        {
            isFinished = true;
            timerText.text = "FINISH!";
            timerText.color = Color.green;
            Debug.Log("Berhasil Finish! Menuju level selanjutnya...");
            
            // Pindah ke level 2 setelah 3 detik
            Invoke("LoadNextLevel", 3f); 
        }
    }

    void LoadNextLevel()
    {
        // Perintah untuk pindah ke scene level2
        SceneManager.LoadScene(nextLevelName);
    }

    void DoGameOver()
    {
        isGameOver = true;
        timerText.text = "GAME OVER";
        timerText.color = Color.red;
        Invoke("RestartGame", 3f); // Kalau mati tetap restart level 1
    }

    void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}