using UnityEngine;

public class GroundCheck : MonoBehaviour
{
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Ground"))
        {
            collision.transform.position += Vector3.right * 32f;
        }
    }
}
