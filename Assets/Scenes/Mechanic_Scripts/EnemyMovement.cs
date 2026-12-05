using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public float speed = 2f;

    public float stoppingDistance = 5f;

    public Transform player;

private Rigidbody2D rb;

    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>(); 
    }


    void Update()
    {
        if (player == null)
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            return;

        }
        float distance = player.position.x - transform.position.x;

        if (distance > stoppingDistance)

            rb.linearVelocity = new Vector2(speed, rb.linearVelocity.y);
        else if (distance < -stoppingDistance)
            rb.linearVelocity = new Vector2(-speed, rb.linearVelocity.y);

        else

            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
    }
}  

