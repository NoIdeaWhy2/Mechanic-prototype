using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 20f;
    public int damage = 40;
    public Rigidbody2D rb;
    public bool isEnemyBullet = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb.linearVelocity = transform.right * speed; 
    }

   void OnTriggerEnter2D (Collider2D hitInfo)
    {
      if (isEnemyBullet)
        {
            PlayerHealth player = hitInfo.GetComponent<PlayerHealth>();

            if (player != null)
            {
                player.TakeDamage(damage);

            }
        }
        else
        {
            Enemy enemy = hitInfo.GetComponent<Enemy>();

            if (enemy != null)
            {

                enemy.TakeDamage(damage);
            }

        }
        Destroy(gameObject); 
    }


    
}
