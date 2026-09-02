using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    [Header("Pengaturan Spawn (Prefab)")]
    public GameObject[] obstaclePrefabs; 
    public GameObject itemPrefab; 

    [Range(0, 100)] 
    public float itemSpawnChance = 15f; 

    [Header("Pengaturan Jarak (Lebih Natural!)")]
    public float minJarakSpawn = 6f;  // Jarak vertikal terdekat (meter) antar rintangan
    public float maxJarakSpawn = 12f; // Jarak vertikal terjauh
    
    [Header("Pengaturan Posisi")]
    public float spawnHeight = 7f; 
    public float laneDistance = 1.5f; 

    private float timer;
    private float currentJarakTarget;
    private int lastLane = -1; // Mengingat lajur sebelumnya untuk mencegah jebakan

    void Start()
    {
        SetRandomJarak();
        SpawnObject();
    }

    void Update()
    {
        timer += Time.deltaTime;

        // RUMUS FISIKA: Waktu Tunggu = Jarak / Kecepatan Saat Ini
        float currentSpeed = GameManager.instance.globalSpeed;
        float waktuTunggu = currentJarakTarget / currentSpeed;

        if (timer >= waktuTunggu)
        {
            SpawnObject();
            timer = 0f; 
            SetRandomJarak(); 
        }
    }

    void SpawnObject()
    {
        // --- LOGIKA MENCEGAH DEAD-END ---
        int randomLane = Random.Range(0, 2); 
        
        // Jika jarak spawn sangat dekat (kurang dari 8 meter), 
        // PAKSA rintangan baru muncul di lajur yang SAMA dengan rintangan sebelumnya.
        // Ini memastikan lajur sebelahnya selalu kosong sebagai jalan keluar!
        if (currentJarakTarget <= 8f && lastLane != -1)
        {
            randomLane = lastLane; 
        }

        // Simpan lajur ini untuk pengecekan berikutnya
        lastLane = randomLane; 

        float spawnX = (randomLane == 0) ? -laneDistance : laneDistance;
        Vector2 spawnPosition = new Vector2(spawnX, spawnHeight);
        
        float randomChance = Random.Range(0f, 100f);
        GameObject objectToSpawn;

        if (randomChance <= itemSpawnChance)
        {
            objectToSpawn = itemPrefab; 
        }
        else
        {
            int randomIndex = Random.Range(0, obstaclePrefabs.Length);
            objectToSpawn = obstaclePrefabs[randomIndex];
        }

        Instantiate(objectToSpawn, spawnPosition, Quaternion.identity);
    }

    void SetRandomJarak()
    {
        currentJarakTarget = Random.Range(minJarakSpawn, maxJarakSpawn);
    }
}