using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;     
    public int enemyCount = 10;         
    public Vector2 spawnAreaSize = new Vector2(10f, 5f);

    void Start()
    {
        SpawnEnemies();
    }

    private void SpawnEnemies()
    {
        for (int i = 0; i < enemyCount; i++)
        {
            Vector2 randomPos = GetRandomPosition();
            Instantiate(enemyPrefab, randomPos, Quaternion.identity);
        }
    }

    private Vector2 GetRandomPosition()
    {
        Vector2 center = transform.position;
        float x = Random.Range(center.x - spawnAreaSize.x / 2, center.x + spawnAreaSize.x / 2);
        float y = Random.Range(center.y - spawnAreaSize.y / 2, center.y + spawnAreaSize.y / 2);
        return new Vector2(x, y);
    }

    // Рисуем область в редакторе
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(transform.position, new Vector3(spawnAreaSize.x, spawnAreaSize.y, 0));
    }
}
