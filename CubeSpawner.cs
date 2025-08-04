using UnityEngine;

public class CubeSpawner : MonoBehaviour
{
    public GameObject cubePrefab;
    public int initialCount = 5;
    public float spawnRange = 10f;

    void Start()
    {
        for (int i = 0; i < initialCount; i++)
        {
            SpawnCube();
        }
    }

    public void SpawnCube()
    {
        Vector3 randomPos = new Vector3(
            Random.Range(-spawnRange, spawnRange),
            0.5f,
            Random.Range(-spawnRange, spawnRange)
        );

        Instantiate(cubePrefab, randomPos, Quaternion.identity);
    }
}
