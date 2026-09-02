using UnityEngine;
using TMPro; 

public class GameManager : MonoBehaviour
{
    public static GameManager instance; 

    [Header("UI & Skor")]
    public TextMeshProUGUI scoreText; 
    public float skorMeter = 0f; 

    [Header("Transisi Luar Angkasa")]
    public float batasLuarAngkasa = 500f; 
    public bool isLuarAngkasa = false; 

    [Header("Visual Background")]
    public GameObject normalBackground; // Masukkan Background biasa di sini
    public GameObject spaceBackground;  // Masukkan Background luar angkasa di sini

    [Header("Pengaturan Kecepatan")]
    public float globalSpeed = 5f; 
    public float speedIncreaseRate = 0.2f; 

    void Awake()
    {
        if (instance == null) instance = this;
    }

    void Start()
    {
        // Pastikan di awal game background normal nyala, luar angkasa mati
        if (normalBackground != null) normalBackground.SetActive(true);
        if (spaceBackground != null) spaceBackground.SetActive(false);
    }

    void Update()
    {
        globalSpeed += speedIncreaseRate * Time.deltaTime;
        skorMeter += globalSpeed * Time.deltaTime;
        scoreText.text = Mathf.FloorToInt(skorMeter).ToString() + " m";

        // Cek transisi luar angkasa
        if (skorMeter >= batasLuarAngkasa && !isLuarAngkasa)
        {
            AktifkanFaseLuarAngkasa();
        }
    }

    void AktifkanFaseLuarAngkasa()
    {
        isLuarAngkasa = true;
        Debug.Log("SELAMAT DATANG DI LUAR ANGKASA!");

        // Ganti visual background
        if (normalBackground != null) normalBackground.SetActive(false);
        if (spaceBackground != null) spaceBackground.SetActive(true);

        // Nanti di sini kita bisa tambahkan efek lain (misal teks "MASUK ATMOSFER!" atau ubah gravitasi/kecepatan)
    }
}