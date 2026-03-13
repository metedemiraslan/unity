using UnityEngine;

public partial class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public float spawnRate = 2f;
    public float xRange = 8f; // Düşmanların hangi genişlikte doğacağı

    void Start()
    {
        InvokeRepeating("SpawnEnemy", 0, spawnRate);
    }

    void SpawnEnemy()
    {
        Vector3 spawnPos = new Vector3(Random.Range(-xRange, xRange), 0.5f, transform.position.z);
        Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
    }
}