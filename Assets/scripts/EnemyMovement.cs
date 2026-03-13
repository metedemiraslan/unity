using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public float speed = 5f;

    void Update()
    {
        // Düşman sürekli oyuncunun olduğu yöne (geriye) doğru gider
        transform.Translate(Vector3.back * speed * Time.deltaTime);
    }
}