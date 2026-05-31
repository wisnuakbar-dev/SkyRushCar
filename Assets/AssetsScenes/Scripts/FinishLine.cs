using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class FinishLine : MonoBehaviour
{
    [Header("UI Elements")]
    public GameObject winPanel;
    public TextMeshProUGUI statusText;
    public Button actionButton;
    public TextMeshProUGUI buttonText;

    [Header("Settings")]
    public string namaSceneTujuan = "level2";
    public string pesanStatus = "Level Clear!";
    public bool isLastLevel = false;

    private void Start()
    {
        if (winPanel != null) winPanel.SetActive(false);
        if (actionButton != null) actionButton.onClick.AddListener(HandleButtonClick);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (winPanel != null) winPanel.SetActive(true);
            if (statusText != null) statusText.text = pesanStatus;

            Time.timeScale = 0f; 

            // STOP TIMER LOGIC
            // Ganti "TimerLap" di bawah ini dengan nama script timer kamu yang sebenarnya
            // Jika nama scriptmu adalah 'Timer', ganti menjadi FindAnyObjectByType<Timer>()
            var scriptTimer = Object.FindAnyObjectByType<GameTimer>(); 
            
            if (scriptTimer != null)
            {
                scriptTimer.enabled = false;
            }

            if (buttonText != null)
            {
                buttonText.text = isLastLevel ? "Selesai" : "Lanjut";
            }
        }
    }

    void HandleButtonClick()
    {
        Time.timeScale = 1f;
        if (isLastLevel)
        {
            SceneManager.LoadScene(0); 
        }
        else
        {
            SceneManager.LoadScene(namaSceneTujuan);
        }
    }
}