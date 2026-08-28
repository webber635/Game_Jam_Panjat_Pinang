using UnityEngine;

public class GameManager : MonoBehaviour
{
    // Memudahkan script lain untuk memanggil GameManager
    public static GameManager instance; 

    [Header("Pengaturan Kecepatan")]
    public float globalSpeed = 5f; // Kecepatan awal jatuhnya objek
    public float speedIncreaseRate = 0.2f; // Seberapa cepat penambahan kecepatannya tiap detik

    void Awake()
    {
        // Menyimpan status GameManager
        if (instance == null) instance = this;
    }

    void Update()
    {
        // Menambahkan kecepatan secara perlahan setiap detik
        globalSpeed += speedIncreaseRate * Time.deltaTime;
    }
}