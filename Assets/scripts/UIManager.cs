using UnityEngine;
using UnityEngine.SceneManagement; // Sahne yönetimi için gerekli

public class UIManager : MonoBehaviour
{
    public GameObject gameOverPanel; // Inspector'dan paneli buraya sürükleyeceğiz

    public void ShowGameOver()
    {
        gameOverPanel.SetActive(true); // Paneli görünür yapar
        Time.timeScale = 0f;          // Oyunu durdurur
    }

    public void RestartGame()
    {
        Time.timeScale = 1f; // ÖNEMLİ: Zamanı tekrar akıtmamız lazım!
        // Mevcut sahneyi en baştan yükler
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}