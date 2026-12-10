using JetBrains.Annotations;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public float SpawnSpeed = 1f; // Speed at which objects are spawned
    public GameObject objectToSpawn; // The object to be spawned
    public float minSpawnPos; // Minimum position for spawning
    public float maxSpawnPos; // Maximum position for spawning
    public Transform player; // Reference to the player's transform

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InvokeRepeating("SpawnEnemy", 0f, SpawnSpeed); // Call the Spawn method repeatedly at the specified interval
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SpawnEnemy()
    {
        float randomX = Random.Range(-maxSpawnPos, maxSpawnPos);
        if (randomX < minSpawnPos && randomX > 0)
            randomX = minSpawnPos;
        else if (randomX > -minSpawnPos && randomX < 0)
            randomX = -minSpawnPos;

        float randomZ = Random.Range(-maxSpawnPos, maxSpawnPos);
        if (randomZ < minSpawnPos && randomZ > 0)
            randomZ = minSpawnPos;
        else if (randomZ > -minSpawnPos && randomZ < 0)
            randomZ = -minSpawnPos;
        
        Vector3 spawnPos = new Vector3(Random.Range(minSpawnPos, maxSpawnPos), 0, Random.Range(minSpawnPos, maxSpawnPos));
        GameObject enemySpawned = Instantiate(objectToSpawn, player.position, Quaternion.identity);
        enemySpawned.transform.position = player.position + spawnPos;
        enemySpawned.GetComponent<Rigidbody>().isKinematic = true;
    }
}
