
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Przeciwnik")]
    public GameObject enemyPrefab;
    public Transform player;

    [Header("Obszar spawnowania")]
    public BoxCollider spawnArea;
    public float minDistanceFromPlayer = 8f;

    [Header("Ustawienia spawnu")]
    public int maxEnemies = 5;
    public float spawnInterval = 5f;

    private int currentEnemies = 0;
    private float nextSpawnTime = 0f;

    private void Update()
    {
        if (Time.time >= nextSpawnTime &&
            currentEnemies < maxEnemies)
        {
            SpawnEnemy();
            nextSpawnTime = Time.time + spawnInterval;
        }
    }

    private void SpawnEnemy()
    {
        if (enemyPrefab == null || spawnArea == null)
            return;

        Bounds bounds = spawnArea.bounds;

        for (int i = 0; i < 30; i++)
        {
            float x = Random.Range(bounds.min.x, bounds.max.x);
            float z = Random.Range(bounds.min.z, bounds.max.z);
            float y = bounds.min.y;

            Vector3 spawnPosition = new Vector3(x, y, z);

            if (player != null &&
                Vector3.Distance(spawnPosition, player.position)
                < minDistanceFromPlayer)
            {
                continue;
            }

            GameObject enemy = Instantiate(
                enemyPrefab,
                spawnPosition,
                Quaternion.identity
            );

            EnemyAI enemyAI = enemy.GetComponent<EnemyAI>();

            if (enemyAI != null)
                enemyAI.player = player;

            currentEnemies++;
            return;
        }

        Debug.LogWarning(
            "Nie znaleziono odpowiedniego miejsca na spawn przeciwnika."
        );
    }
}
