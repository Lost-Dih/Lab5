using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject[] enemyPrefab;
    public GameObject powerupPrefab;

    public float zEnemySpawn = 12f;
    public float xSpawnBound = 16f;

    public float zPowerupRange = 5f;

    public float ySpawn = 0.75f;

    public float powerupSpawnTimer = 5f; // Time interval between spawns

    private float enemySpawnTimer = 1f;

    private float startDelay = 1f; // Delay before the first spawn

    public void Start()
    {
        // Start spawning enemies and powerups at regular intervals
        InvokeRepeating("SpawnEnemy", startDelay, enemySpawnTimer);
        InvokeRepeating("SpawnPowerup", startDelay, powerupSpawnTimer);
    }

    public void Update()
    {
        // Optional: You can add any logic here that needs to be checked every frame
    }

    void SpawnEnemy()
    {
        float randomX = Random.Range(-xSpawnBound, xSpawnBound);
        int randomIndex = Random.Range(0, enemyPrefab.Length);

        Vector3 spawnPos = new Vector3(randomX, ySpawn, zEnemySpawn);
        Instantiate(enemyPrefab[randomIndex], spawnPos, enemyPrefab[randomIndex].transform.rotation);
    }

    void SpawnPowerup()
    {
        float randomX = Random.Range(-xSpawnBound, xSpawnBound);
        float randomZ = Random.Range(-zPowerupRange, zPowerupRange);

        Vector3 spawnPos = new Vector3(randomX, ySpawn, randomZ);
        Instantiate(powerupPrefab, spawnPos, powerupPrefab.transform.rotation);
    }
}