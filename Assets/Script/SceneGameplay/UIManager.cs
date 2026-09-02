using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    // Fungsi untuk tombol Main Lagi
    public void RestartGame()
    {
        Time.timeScale = 1f; // Wajib kembalikan timeScale ke 1 sebelum reload scene!
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Fungsi untuk tombol Home (sementara mereload ke scene menu jika sudah ada, atau meload scene 0)
    public void GoToHome()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu"); // Ganti dengan nama scene menu utamamu nanti
    }
}