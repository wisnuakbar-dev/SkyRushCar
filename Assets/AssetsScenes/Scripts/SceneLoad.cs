using UnityEngine;
using UnityEngine.SceneManagement; // Penting untuk pindah scene

public class SceneLoad : MonoBehaviour
{
    public void MulaiGame()
    {
        // Pastikan nama "level1" sama persis dengan nama file scene kamu
        SceneManager.LoadScene("level1");
    }

    public void KeluarGame()
    {
        Application.Quit();
        Debug.Log("Game Keluar!");
    }
}