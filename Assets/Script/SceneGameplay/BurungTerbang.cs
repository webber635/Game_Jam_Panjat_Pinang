using UnityEngine;

public class BurungTerbang : MonoBehaviour
{
    [Header("Pengaturan Burung")]
    public float speedX = 6f; 
    public float startEdgeX = 10f; 
    public float minY = 2f; 
    public float maxY = 5f; 

    void Start()
    {
        float randomY = Random.Range(minY, maxY);

        // Tentukan apakah burung muncul dari Kiri atau Kanan
        if (transform.position.x > 0)
        {
            // Muncul dari KANAN, tapi HANYA terbang sampai batas tengah (X = 0) atau melintas setengah
            transform.position = new Vector3(startEdgeX, randomY, transform.position.z);
            speedX = -Mathf.Abs(speedX); // Terbang ke Kiri
        }
        else
        {
            // Muncul dari KIRI, terbang ke KANAN
            transform.position = new Vector3(-startEdgeX, randomY, transform.position.z);
            speedX = Mathf.Abs(speedX); // Terbang ke Kanan
        }
    }

    void Update()
    {
        transform.Translate(Vector3.right * speedX * Time.deltaTime);

        // Hancurkan burung jika sudah melewati batas seberang layar (hemat memori)
        if (Mathf.Abs(transform.position.x) > 12f)
        {
            Destroy(gameObject);
        }
    }
}