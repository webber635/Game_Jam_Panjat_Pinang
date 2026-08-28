using UnityEngine;

public class BurungTerbang : MonoBehaviour
{
    [Header("Pengaturan Burung")]
    public float speedX = 6f; // Kecepatan terbang horizontal
    public float startEdgeX = 10f; // Jarak luar layar (batas X)
    
    [Header("Ketinggian Muncul (Y)")]
    public float minY = 2f; // Minimal ketinggian burung muncul
    public float maxY = 5f; // Maksimal ketinggian burung muncul

    void Start()
    {
        // 1. Tentukan ketinggian (Y) secara acak agar burung tidak selalu di satu titik
        // (Kita atur di sekitar angka 2-5 agar burung sempat terlihat sebelum turun melewati pemain)
        float randomY = Random.Range(minY, maxY);

        // 2. Cek posisi awal dari Spawner, lalu pindahkan burung ke ujung layar!
        if (transform.position.x > 0)
        {
            // Jika awalnya ditaruh di lajur kanan, pindahkan ke LUAR LAYAR KANAN
            transform.position = new Vector3(startEdgeX, randomY, transform.position.z);
            speedX = -Mathf.Abs(speedX); // Set agar terbang ke KIRI
        }
        else
        {
            // Jika awalnya ditaruh di lajur kiri, pindahkan ke LUAR LAYAR KIRI
            transform.position = new Vector3(-startEdgeX, randomY, transform.position.z);
            speedX = Mathf.Abs(speedX); // Set agar terbang ke KANAN
        }
    }

    void Update()
    {
        // Bergerak secara horizontal (sumbu X)
        transform.Translate(Vector3.right * speedX * Time.deltaTime);
    }
}