using UnityEngine;
using UnityEngine.InputSystem; // Hata almamak için yeni giriş sistemini ekledik

public class PlayerController : MonoBehaviour
{
    [Header("Hareket Ayarları")]
    public float speed = 12f;

    [Header("UI Bağlantısı")]
    public UIManager uiManager; // Inspector'dan GameManager'ı buraya sürükleyeceğiz

    void Update()
    {
        // Zaman durmuşsa (Game Over) hareket etmeyi engelle
        if (Time.timeScale == 0) return;

        MovePlayer();
    }

    void MovePlayer()
    {
        float moveHorizontal = 0f;
        float moveVertical = 0f;

        // Klavyeden girişleri kontrol et (Yeni Input System)
        if (Keyboard.current != null)
        {
            // Yatay Hareket (A-D)
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) moveHorizontal = -1f;
            else if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) moveHorizontal = 1f;

            // Dikey Hareket (W-S)
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) moveVertical = 1f;
            else if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) moveVertical = -1f;
        }

        // Hareket yönünü oluştur (X ve Z ekseninde)
        Vector3 movement = new Vector3(moveHorizontal, 0.0f, moveVertical);

        // Karakteri dünya koordinatlarına göre hareket ettir
        // Space.World eklemezsek karakter kendi etrafında dönerse yönler karışır
        transform.Translate(movement * speed * Time.deltaTime, Space.World);
    }

    private void OnCollisionEnter(Collision collision)
    {
        // Eğer çarptığımız nesnenin Tag'i "Enemy" ise
        if (collision.gameObject.CompareTag("Enemy"))
        {
            Debug.Log("Çarpışma gerçekleşti!");
            
            // UI Manager üzerinden Game Over ekranını aç
            if (uiManager != null)
            {
                uiManager.ShowGameOver();
            }
            else
            {
                Debug.LogError("UIManager, PlayerController'a atanmamış!");
                Time.timeScale = 0f; // UI yoksa bile oyunu durdur
            }
        }
    }
}