using UnityEngine;

public class SpawnerScript : MonoBehaviour
{
    public GameObject objectPrefab;
    public float spawnRate = 1.5f;
    public float minSpawnRate = 0.2f;
    public float difficultScaler = 0.05f;
    public float xRange = 9.96f;

    private float timer = 0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       
    }
   
    // Update is called once per frame
    void Update()
    {
        if (GameManagerScript.instance.isGameOver) return;

        timer += Time.deltaTime;
        if(timer >= spawnRate)
        {
            SpawnObstacle();
            timer = 0f;

            if(spawnRate > minSpawnRate)
            {
                spawnRate -= difficultScaler;
            }
        }
    }
    public void SpawnObstacle()
    {
        float randomX = Random.Range(xRange, -xRange);
        Vector3 spawnPosition = new Vector3(randomX, transform.position.y, 0);
        Instantiate(objectPrefab, spawnPosition, Quaternion.identity);
    }
}
