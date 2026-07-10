// using UnityEngine;
// using TMPro;
// using UnityEngine.SceneManagement;
// using UnityEngine.UI;

// public class FinishLine : MonoBehaviour
// {
//     [Header("UI Elements")]
//     public GameObject winPanel;
//     public TextMeshProUGUI statusText;
//     public Button actionButton;
//     public TextMeshProUGUI buttonText;

//     [Header("Settings")]
//     public string namaSceneTujuan = "level2";
//     public string pesanStatus = "Level Clear!";
//     public bool isLastLevel = false;

//     private void Start()
//     {
//         if (winPanel != null) winPanel.SetActive(false);
//         if (actionButton != null) actionButton.onClick.AddListener(HandleButtonClick);
//     }

//     private void OnTriggerEnter(Collider other)
//     {
//         if (other.CompareTag("Player"))
//         {
//             if (winPanel != null) winPanel.SetActive(true);
//             if (statusText != null) statusText.text = pesanStatus;

//             Time.timeScale = 0f; 

//             // STOP TIMER LOGIC
//             // Ganti "TimerLap" di bawah ini dengan nama script timer kamu yang sebenarnya
//             // Jika nama scriptmu adalah 'Timer', ganti menjadi FindAnyObjectByType<Timer>()
//             var scriptTimer = Object.FindAnyObjectByType<GameTimer>(); 
            
//             if (scriptTimer != null)
//             {
//                 scriptTimer.enabled = false;
//             }

//             if (buttonText != null)
//             {
//                 buttonText.text = isLastLevel ? "Selesai" : "Lanjut";
//             }
//         }
//     }

//     void HandleButtonClick()
//     {
//         Time.timeScale = 1f;
//         if (isLastLevel)
//         {
//             SceneManager.LoadScene(0); 
//         }
//         else
//         {
//             SceneManager.LoadScene(namaSceneTujuan);
//         }
//     }
// }

using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class FinishLine : MonoBehaviour
{
    [Header("UI Elements")]
    public GameObject winPanel; 
    public TextMeshProUGUI statusText; 

    [Header("Settings")]
    public string pesanFinish = "TAMAT";
    public float jedaWaktuPindah = 3f;
    public bool isLastLevel = true; // SEKARANG SUDAH MUNCUL LAGI

private void OnTriggerEnter(Collider other)
    {
        // HAPUS SEMENTARA baris "if other.CompareTag"
        // Kita tes apakah benda APA PUN yang lewat bisa memicu finish
        
        Debug.Log("ADA BENDA MENABRAK SAYA: " + other.name); // Cek nama benda di Console

        if (winPanel != null) winPanel.SetActive(true);
        if (statusText != null) statusText.text = pesanFinish;
        Time.timeScale = 0f; 
        
        var scriptTimer = Object.FindAnyObjectByType<GameTimer>(); 
        if (scriptTimer != null) scriptTimer.enabled = false;

        SceneLoad.harusBukaPilihLevel = true;
        StartCoroutine(ProsesPindahOtomatis());
    }

    IEnumerator ProsesPindahOtomatis()
    {
        yield return new WaitForSecondsRealtime(jedaWaktuPindah);
        Time.timeScale = 1f; 
        SceneManager.LoadScene("MainMenu_Pro");
    }
}