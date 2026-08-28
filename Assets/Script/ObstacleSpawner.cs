using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    [Header("Pengaturan Spawn")]
    // Perhatikan bagian ini, sekarang menggunakan tanda [] (Array) dan berakhiran huruf 's'
    public GameObject[] obstaclePrefabs; 
    public GameObject itemPrefab; 

    [Range(0, 100)] 
    public float itemSpawnChance = 15f; 

    [Header("Pengaturan Waktu (Detik)")]
    public float minSpawnInterval = 1.5f; 
    public float maxSpawnInterval = 3f; 
    
    [Header("Pengaturan Posisi")]
    public float spawnHeight = 7f; 
    public float laneDistance = 1.5f; 

    private float timer;
    private float currentSpawnInterval;

    void Start()
    {
        SetRandomInterval();
        SpawnObject();
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= currentSpawnInterval)
        {
            SpawnObject();
            timer = 0f; 
            SetRandomInterval(); 
        }
    }

    void SpawnObject()
    {
        int randomLane = Random.Range(0, 2); 
        float spawnX = (randomLane == 0) ? -laneDistance : laneDistance;
        Vector2 spawnPosition = new Vector2(spawnX, spawnHeight);
        
        float randomChance = Random.Range(0f, 100f);
        GameObject objectToSpawn;

        if (randomChance <= itemSpawnChance)
        {
            objectToSpawn = itemPrefab; // Keluar Item
        }
        else
        {
            // Memilih satu rintangan acak dari daftar yang kamu buat
            int randomIndex = Random.Range(0, obstaclePrefabs.Length);
            objectToSpawn = obstaclePrefabs[randomIndex];
        }

        Instantiate(objectToSpawn, spawnPosition, Quaternion.identity);
    }

    void SetRandomInterval()
    {
        currentSpawnInterval = Random.Range(minSpawnInterval, maxSpawnInterval);
    }
}