using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    // Fungsi untuk tombol Mulai Bermain
    public void PlayGame()
    {
        // Ganti "Gameplay" dengan nama persis scene permainan panjat pinangmu
        SceneManager.LoadScene("Gameplay"); 
    }

    // Fungsi untuk tombol Keluar Game
    public void QuitGame()
    {
        Debug.Log("Keluar Game...");
        Application.Quit();
    }
}