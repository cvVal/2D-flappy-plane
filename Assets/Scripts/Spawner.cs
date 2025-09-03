using UnityEngine;

public class Spawner : MonoBehaviour
{

    [SerializeField] private GameObject m_spikePrefab;
    [SerializeField] private float m_spawnInterval = 2f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       InvokeRepeating(nameof(SpawnSpike), 0f, m_spawnInterval);
    }

    // Update is called once per frame
    void Update()
    {

    }

    void SpawnSpike()
    {
        Instantiate(m_spikePrefab, transform.position, Quaternion.identity);
    }
}
