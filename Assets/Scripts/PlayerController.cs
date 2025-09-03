using UnityEngine;

public class PlayerController : MonoBehaviour
{
    Rigidbody2D rb;
    [SerializeField] private float m_thrust = 5f;

    [SerializeField] private GameManager m_gameManager;

    private float m_coolDown = 0.2f;
    private float m_counter = 0f;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        m_counter += Time.deltaTime;

        if (Input.GetButtonDown("Fire1") && m_counter > m_coolDown)
        {
            rb.linearVelocity = Vector2.zero;
            rb.AddForce(Vector2.up * m_thrust, ForceMode2D.Impulse);
            m_counter = 0f;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Spike") || collision.gameObject.CompareTag("Ground"))
        {
            m_gameManager.GameOver();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("ScoreZone"))
        {
            m_gameManager.AddPoints();
        }
    }
}
