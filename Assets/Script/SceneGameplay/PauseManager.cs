using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    public GameObject pausePanel; // Seret PausePanel ke sini di Inspector
    private bool isPaused = false;

    void Update()
    {
        // Mendeteksi tombol Escape (PC) atau bisa disesuaikan untuk tombol pause di layar (Mobile)
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
    }

    public void PauseGame()
    {
        isPaused = true;
        if (pausePanel != null) pausePanel.SetActive(true);
        Time.timeScale = 0f; // Menghentikan seluruh waktu & pergerakan game
    }

    public void ResumeGame()
    {
        isPaused = false;
        if (pausePanel != null) pausePanel.SetActive(false);
        Time.timeScale = 1f; // Mengembalikan waktu game normal
    }

    public void RestartGame()
    {
        Time.timeScale = 1f; // Wajib kembalikan timeScale ke 1 sebelum reload scene!
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToHome()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}