using UnityEngine;
using UnityEngine.UI; 
using TMPro; 

public class PlayerController : MonoBehaviour
{
    [Header("Pengaturan Gerak")]
    public float laneDistance = 1.5f; 
    public float switchSpeed = 10f;   
    private float targetX; 
    private Vector2 startTouch;
    public float minSwipeDistance = 50f;

    [Header("Sistem Stamina")]
    public float maxStamina = 100f;
    public float currentStamina;
    public float staminaDrainRate = 3f; 
    public float penaltyObstacle = 25f; 
    public Slider staminaSlider;
    public float staminaLerpSpeed = 10f; 

    [Header("Sistem Minum (Pengereman & Instant Penalty)")]
    public bool isDrinking = false;
    public Slider drinkSlider; 
    public float drinkLevel = 100f; 
    
    public float maxDrainRate = 60f; 
    public float minDrainRate = 15f; 
    private float currentDrainRate;  
    public float brakePower = 25f;   
    
    public float penaltyChoke = 30f; 
    public float staminaRecoveryMultiplier = 0.5f; 

    [Header("UI Teks Peringatan Minum")]
    public TextMeshProUGUI warningText; 

    [Header("Sistem Skor & UI Game Over")]
    public float currentMeter = 0f;          // Menghitung ketinggian / meter
    public TextMeshProUGUI meterText;        // Teks meter saat bermain
    public GameObject gameOverPanel;         // Referensi ke panel Game Over
    public TextMeshProUGUI finalScoreText;   // Teks skor akhir di dalam panel

    void Start()
    {
        targetX = laneDistance; 
        currentStamina = maxStamina;
        if (staminaSlider != null) staminaSlider.value = currentStamina;
        
        if (drinkSlider != null) drinkSlider.gameObject.SetActive(false); 
        if (warningText != null) warningText.gameObject.SetActive(false); 
    }

    void Update()
    {
        HandleInput();
        MovePlayer();
        HandleStamina();

        if (staminaSlider != null)
        {
            staminaSlider.value = Mathf.Lerp(staminaSlider.value, currentStamina, staminaLerpSpeed * Time.deltaTime);
        }

        if (isDrinking)
        {
            HandleDrinkingMechanic();
        }

        if (currentStamina > 0)
        {
        currentMeter += Time.deltaTime * 10f; // Ketinggian bertambah 10 meter tiap detik
        if (meterText != null) meterText.text = Mathf.FloorToInt(currentMeter) + " m";
        }
    }

    void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow)) targetX = -laneDistance;
        else if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow)) targetX = laneDistance;

        if (Input.GetMouseButtonDown(0)) startTouch = Input.mousePosition;
        if (Input.GetMouseButtonUp(0)) 
        {
            Vector2 endTouch = Input.mousePosition;
            if (Vector2.Distance(startTouch, endTouch) > minSwipeDistance)
            {
                Vector2 direction = endTouch - startTouch;
                if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y)) 
                {
                    if (direction.x < 0) targetX = -laneDistance; 
                    else targetX = laneDistance; 
                }
            }
        }
    }

    void MovePlayer()
    {
        Vector2 targetPosition = new Vector2(targetX, transform.position.y);
        transform.position = Vector2.Lerp(transform.position, targetPosition, switchSpeed * Time.deltaTime);
    }

    void HandleStamina()
    {
        if (currentStamina > 0)
        {
            currentStamina -= staminaDrainRate * Time.deltaTime;

            if (currentStamina <= 0)
            {
                currentStamina = 0;
                CekGameOver();
            }
        }
    }

    void HandleDrinkingMechanic()
    {
        currentDrainRate = Mathf.MoveTowards(currentDrainRate, maxDrainRate, 50f * Time.deltaTime);

        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(1))
        {
            currentDrainRate -= brakePower;
            if (currentDrainRate < minDrainRate) currentDrainRate = minDrainRate; 
        }

        float drainedThisFrame = currentDrainRate * Time.deltaTime;
        if (drainedThisFrame > drinkLevel) drainedThisFrame = drinkLevel;

        drinkLevel -= drainedThisFrame;
        drinkSlider.value = Mathf.Lerp(drinkSlider.value, drinkLevel, 15f * Time.deltaTime);

        currentStamina += (drainedThisFrame * staminaRecoveryMultiplier);
        if (currentStamina > maxStamina) currentStamina = maxStamina;

        // Panggil fungsi pengecekan warning
        HandleDrinkWarningText();

        // PENALTI: Aktif HANYA JIKA sisa air di bawah 30% DAN pemain masih ngebut (tidak nge-rem)
        float warningThreshold = maxDrainRate * 0.7f;
        if (drinkLevel <= 20f && currentDrainRate >= warningThreshold)
        {
            TersedakGagal();
            return;
        }

        if (drinkLevel <= 0.5f) 
        {
            isDrinking = false;
            drinkSlider.gameObject.SetActive(false);
            if (warningText != null) warningText.gameObject.SetActive(false); 
            Debug.Log("SEGAR! Minum dengan aman sampai habis.");
        }
    }



    void TersedakGagal()
    {
        isDrinking = false;
        drinkSlider.gameObject.SetActive(false);
        if (warningText != null) warningText.gameObject.SetActive(false); 

        currentStamina -= penaltyChoke; 
        Debug.Log("UHUK! TERSEDAK! Kecepatan minum terlalu tinggi!");
        CekGameOver();
    }

    void HandleDrinkWarningText()
    {
        if (warningText == null) return;

        float warningThreshold = maxDrainRate * 0.7f;

        // WARNING MUNCUL MURNI BERDASARKAN KECERPATAN (DRAIN SPEED) SAJA
        // Kapan pun kecepatan menyentuh 70% dari max, teks langsung menyala!
        if (currentDrainRate >= warningThreshold)
        {
            warningText.gameObject.SetActive(true); 
            warningText.color = Color.red; 
        }
        else
        {
            warningText.gameObject.SetActive(false); 
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Obstacle"))
        {
            currentStamina -= penaltyObstacle;
            Debug.Log("Nabrak rintangan! Sisa stamina: " + currentStamina);
            Destroy(collision.gameObject);
            CekGameOver();
        }
        else if (collision.CompareTag("Item"))
        {
            if (!isDrinking) 
            {
                isDrinking = true;
                drinkLevel = 100f; 
                drinkSlider.value = 100f;
                currentDrainRate = minDrainRate; // Mulai dari minDrainRate agar tidak terlalu lambat di awal
                drinkSlider.gameObject.SetActive(true); 
                Debug.Log("MULAI MINUM!");
            }
            Destroy(collision.gameObject);
        }
    }

    void CekGameOver()
{
    if (currentStamina <= 0)
    {
        Debug.Log("GAME OVER!");
        
        // Munculkan panel Game Over dan tampilkan skor akhir
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            if (finalScoreText != null)
            {
                finalScoreText.text = "Ketinggian: " + Mathf.FloorToInt(currentMeter) + " m";
            }
        }

        Time.timeScale = 0; // Hentikan waktu game
    }
}
}