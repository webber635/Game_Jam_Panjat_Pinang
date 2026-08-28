using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Pengaturan Posisi")]
    public float laneDistance = 1.5f; 
    public float switchSpeed = 10f;   

    private float targetX; 
    
    [Header("Pengaturan Swipe Mobile")]
    private Vector2 startTouch;
    public float minSwipeDistance = 50f;

    [Header("Sistem Nyawa")]
    public int maxLives = 3;
    private int currentLives;

    void Start()
    {
        // Posisi awal player
        targetX = laneDistance; 

        // Mengisi nyawa penuh di awal game
        currentLives = maxLives;
    }

    void Update()
    {
        // Memanggil fungsi input
        HandleInput();

        // Mengeksekusi pergerakan
        MovePlayer();
    }

    void HandleInput()
    {
        // --- 1. INPUT DESKTOP (Keyboard) ---
        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
        {
            targetX = -laneDistance; // Ke Kiri
        }
        else if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
        {
            targetX = laneDistance; // Ke Kanan
        }

        // --- 2. INPUT MOBILE (Swipe Layar / Klik Tahan Mouse) ---
        if (Input.GetMouseButtonDown(0)) 
        {
            startTouch = Input.mousePosition;
        }
        
        if (Input.GetMouseButtonUp(0)) 
        {
            Vector2 endTouch = Input.mousePosition;
            float distance = Vector2.Distance(startTouch, endTouch);

            if (distance > minSwipeDistance)
            {
                Vector2 direction = endTouch - startTouch;
                
                if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y)) 
                {
                    if (direction.x < 0) 
                        targetX = -laneDistance; // Swipe Kiri
                    else 
                        targetX = laneDistance; // Swipe Kanan
                }
            }
        }
    }

    void MovePlayer()
    {
        // Player hanya berpindah di sumbu X
        Vector2 targetPosition = new Vector2(targetX, transform.position.y);
        transform.position = Vector2.Lerp(transform.position, targetPosition, switchSpeed * Time.deltaTime);
    }

    // --- DETEKSI TABRAKAN ---
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Obstacle"))
        {
            currentLives--; // Kurangi 1 nyawa
            Debug.Log("Aduh nabrak! Sisa nyawa: " + currentLives);
            
            Destroy(collision.gameObject); // Hancurkan rintangan

            if (currentLives <= 0)
            {
                Debug.Log("GAME OVER!");
                Time.timeScale = 0; // Menghentikan seluruh game
            }
        }
        else if (collision.CompareTag("Item"))
        {
            if (currentLives < maxLives)
            {
                currentLives++; // Tambah 1 nyawa
                Debug.Log("Dapat Item! Nyawa sekarang: " + currentLives);
            }
            else
            {
                Debug.Log("Dapat Item, tapi nyawa sudah penuh!");
            }
            
            Destroy(collision.gameObject); // Hancurkan item
        }
    }
}