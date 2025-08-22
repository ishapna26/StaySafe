using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnObstacles : MonoBehaviour
{
    public GameObject obstacle;  // The obstacle prefab to spawn
    public float maxX;           // Maximum X range for spawning
    public float minX;           // Minimum X range for spawning
    public float maxY;           // Maximum Y range for spawning
    public float minY;           // Minimum Y range for spawning
    public float timeBetweenSpawn;  // Time interval between spawns

    private float spawnTime;     // Tracks the next spawn time

    // Update is called once per frame
    void Update()
    {
        // Check if it's time to spawn the next obstacle
        if (Time.time > spawnTime)
        {
            Spawn();  // Call the Spawn method to create an obstacle
            spawnTime = Time.time + timeBetweenSpawn;  // Set the next spawn time
        }
    }

    // Method to spawn obstacles at random positions
    void Spawn()
    {
        // Generate random X and Y positions within the specified range
        float randomX = Random.Range(minX, maxX);
        float randomY = Random.Range(minY, maxY);

        // Instantiate the obstacle at the random position with the spawner's rotation
        Instantiate(obstacle, transform.position + new Vector3(randomX, randomY, 0), transform.rotation);
    }
}
