using UnityEngine;

public class FallReset : MonoBehaviour
{
    public Transform respawnPoint; // Tempat mobil akan muncul kembali
    public float fallThreshold = -10f; // Batas ketinggian jatuh (Y)
    private Rigidbody rb;

    void Start()
    {
        // Mengambil komponen Rigidbody dari mobil
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // Jika posisi mobil lebih rendah dari batas jatuh
        if (transform.position.y < fallThreshold)
        {
            ResetPosition();
        }
    }

    public void ResetPosition()
    {
        if (respawnPoint != null)
        {
            // Pindahkan posisi dan rotasi ke tempat awal
            transform.position = respawnPoint.position;
            transform.rotation = respawnPoint.rotation;

            // Penting: Hentikan kecepatan mobil agar tidak meluncur saat spawn
            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }
            
            Debug.Log("Mobil jatuh! Kembali ke StartLine.");
        }
        else
        {
            Debug.LogWarning("Tolong masukkan objek StartLine ke slot Respawn Point!");
        }
    }
}