using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject[] enemyPrefabs;
    public GameObject bossPrefab;
    public GameObject collectiblePrefab;
    public int enemyCount;
    public int waveNumber = 1;

    private float spawnRange = 9.0f;
    private int finalWave = 4;
    private int endOfWaves = 5;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SpawnEnemyWave(waveNumber);
        Instantiate(collectiblePrefab, GenerateSpawnPosition(), collectiblePrefab.transform.rotation);
    }

    // Update is called once per frame
    void Update()
    {
        enemyCount = FindObjectsByType<Enemy>(FindObjectsSortMode.None).Length;
        if (enemyCount == 0 && waveNumber < finalWave)
        {
            waveNumber++;
            Instantiate(collectiblePrefab, GenerateSpawnPosition(), collectiblePrefab.transform.rotation);
            SpawnEnemyWave(waveNumber);
        }

        if (waveNumber == finalWave)
        {
            Instantiate(collectiblePrefab, GenerateSpawnPosition(), collectiblePrefab.transform.rotation);
            Instantiate(bossPrefab, GenerateSpawnPosition(), bossPrefab.transform.rotation);
            waveNumber = endOfWaves;
        }

    }

    void SpawnEnemyWave(int enemiesToSpawn)
    {
        for (int i = 0; i < enemiesToSpawn; i++)
        {
            int randomIndex = Random.Range(0, enemyPrefabs.Length);
            GameObject enemyPrefab = enemyPrefabs[randomIndex];

            Instantiate(enemyPrefab, GenerateSpawnPosition(), enemyPrefab.transform.rotation);
        }
    }

    private Vector3 GenerateSpawnPosition()
    {
        float spawnPosX = Random.Range(-spawnRange, spawnRange);
        float spawnPosZ = Random.Range(-spawnRange, spawnRange);

        Vector3 randomPos = new Vector3(spawnPosX, 0.5f, spawnPosZ);
        return randomPos;
    }

}
