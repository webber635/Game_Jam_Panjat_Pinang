using UnityEngine;

public class TupaiNakal : MonoBehaviour
{
    public float revealY = 5f; // Pada ketinggian Y berapa tupai ini melompat keluar
    public float jumpSpeed = 10f; // Kecepatan melompat ke lajur

    private float targetX;
    private bool isRevealed = false;

    void Start()
    {
        // Simpan posisi target lajur (kiri/kanan yang diberikan oleh Spawner)
        targetX = transform.position.x; 

        // Pindahkan tupai ke tengah tiang (X = 0) untuk sembunyi
        transform.position = new Vector3(0, transform.position.y, transform.position.z);
    }

    void Update()
    {
        // Jika posisi Y tupai sudah menyentuh batas revealY, dia keluar!
        if (transform.position.y <= revealY)
        {
            isRevealed = true;
        }

        if (isRevealed)
        {
            // Melompat/menggeser ke lajur target (X)
            float newX = Mathf.Lerp(transform.position.x, targetX, jumpSpeed * Time.deltaTime);
            transform.position = new Vector3(newX, transform.position.y, transform.position.z);
        }
    }
}