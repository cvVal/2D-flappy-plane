using UnityEngine;

public class Spike : MonoBehaviour
{
    [SerializeField] private float m_speed = 2f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += m_speed * Time.deltaTime * Vector3.left;
    }
}
