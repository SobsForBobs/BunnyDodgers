using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public float SpawnSpeed = 1f; // Speed at which objects are spawned
    public GameObject objectToSpawn; // The object to be spawned

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InvokeRepeating("Spawn", 0f, SpawnSpeed); // Call the Spawn method repeatedly at the specified interval
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void SpawnObject(GameObject objectToSpawn, Vector3 spawnPosition, Quaternion spawnRotation)
    {
        // Instantiate the object at the specified position and rotation
        Instantiate(objectToSpawn, spawnPosition, spawnRotation);
    }

    private void Spawn()
    {
        if (objectToSpawn != null)
        {
            SpawnObject(objectToSpawn, transform.position, transform.rotation);
        }
    }
}
