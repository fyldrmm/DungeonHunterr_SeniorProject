using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class WaveManager : MonoBehaviour
{
    [Header("Settings")]
    public GameObject enemyPrefab;
    public Transform playerTransform;

    public Transform[] spawnPoints;
    
    [Header("Wave Config")]
    public int currentWave = 0; 
    public int enemiesPerWave = 5;
    public float timeBetweenWaves = 2f;

    [Header("Debug Info")]
    public int enemiesAlive = 0; 
    public bool waveInProgress = false;

    public HealShrine shrine;

    [Header("Enemies")]
    public GameObject pawnPrefab;
    public GameObject shooterPrefab;
    public GameObject tankPrefab;
    public GameObject bossPrefab;

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null)
        {
            playerTransform = p.transform;
        }
        else
        {
            //Debug.LogError("WaveManager: Player not found");
            //return; 
            //At this point, I can spawn enemies without player transform so I am removing these lines
        }

        // Start the first wave automatically
        StartCoroutine(StartNextWave());
    }

    void Update()
    {
        // Check if wave is cleared
        if (waveInProgress && enemiesAlive <= 0) // Changed == to <= for safety
        {
            waveInProgress = false;
            enemiesAlive = 0; // Force reset to 0 just in case
            Debug.Log("Wave Cleared Shrine Active.");
            
            if (shrine != null) shrine.SetState(true);
        }
    }

    IEnumerator StartNextWave()
    {
        yield return new WaitForSeconds(timeBetweenWaves);

        currentWave++;
        
        if (currentWave == 10) // Boss Wave
        {
            // Spawn 1 Boss
            Vector2 spawnPos = GetRandomSpawnPosition();
            Instantiate(bossPrefab, spawnPos, Quaternion.identity);
            enemiesAlive++;
            
            // Turn on UI
            if (UIManager.Instance != null) 
                UIManager.Instance.ToggleBossHealth(true, 2000); // 2000 is boss HP
        }
        else
        {
            // Standard Wave logic
            int enemiesToSpawn = enemiesPerWave + ((currentWave - 1) * 2); 
            
            for (int i = 0; i < enemiesToSpawn; i++)
            {
                SpawnEnemy();
                yield return new WaitForSeconds(0.5f); 
            }

            Debug.Log("Starting Wave " + currentWave + " with " + enemiesToSpawn + " enemies.");
        }

        waveInProgress = true;
    }

    void SpawnEnemy()
    {     

       Vector2 spawnPos = GetRandomSpawnPosition();
        
        // Pick enemy based on Wave
        GameObject enemyToSpawn = pawnPrefab; // Default

        float roll = Random.value; // 0.0 to 1.0 to generate random enemy combination

        if (currentWave >= 3)
        {
            // After wave 3, 30% chance for Shooter
            if (roll > 0.7f) enemyToSpawn = shooterPrefab;
        }
        
        if (currentWave >= 5) // Lowered from 10 for testing
        {
            // After wave 5, 10% Tank, 40% Shooter
            if (roll > 0.9f) enemyToSpawn = tankPrefab;
            else if (roll > 0.5f) enemyToSpawn = shooterPrefab;
        }

        Instantiate(enemyToSpawn, spawnPos, Quaternion.identity);
        enemiesAlive++;
    }

    Vector2 GetRandomSpawnPosition()
    {
        // Pick a random index from the array
        int index = Random.Range(0, spawnPoints.Length);
        return spawnPoints[index].position;
    }

    public void EnemyDied()
    {
        enemiesAlive--;
        Debug.Log("Enemy Died. Enemies remaining: " + enemiesAlive); 
    }

    public void StartNextWaveManual()
    {
        StartCoroutine(StartNextWave());
    }
}