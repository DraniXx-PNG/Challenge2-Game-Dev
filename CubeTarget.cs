using UnityEngine;

public class CubeTarget : MonoBehaviour
{
    private CubeSpawner spawner;
    private ScoreManager scoreManager;

    void Start()
    {
        // Cari spawner & score manager di scene
        spawner = FindObjectOfType<CubeSpawner>();
        scoreManager = FindObjectOfType<ScoreManager>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Tambah skor
            if (scoreManager != null)
            {
                scoreManager.AddScore(1);
            }

            // Spawn cube baru dan hancurkan yang lama
            if (spawner != null)
            {
                spawner.SpawnCube();
            }

            Destroy(gameObject);
        }
    }
}
