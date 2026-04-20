using UnityEngine;

public class SpawnerScript : MonoBehaviour
{
    public GameObject objectPrefab;
    public float spawnRate = 1.5f;
    public float xRange = 9.96f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InvokeRepeating(nameof(SpawnObstacle), 1f, spawnRate);
    }

    public void SpawnObstacle()
    {
        float randomX = Random.Range(xRange, -xRange);
        Vector3 spawnPosition = new Vector3(randomX, transform.position.y, 0);
        Instantiate(objectPrefab, spawnPosition, Quaternion.identity);
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
