using UnityEngine;

public class Spike : MonoBehaviour
{
    [SerializeField] private float m_speed = 2f;
    [SerializeField] private float m_height = 2.5f;
    [SerializeField] private float m_destroyTime = 15f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, m_destroyTime);

        float randomHeight = Random.Range(-m_height, m_height);
        transform.position = new Vector3(transform.position.x, randomHeight, transform.position.z);
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += m_speed * Time.deltaTime * Vector3.left;
    }
}
