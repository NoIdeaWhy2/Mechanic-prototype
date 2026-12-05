using UnityEngine;

public class PlayerHealth : MonoBehaviour
{

public int health = 100;
    public ShieldController shieldController; 
    public void TakeDamage(int damage)
    {
        if (shieldController.isBlocking)
        {
            return;
        }
    health -= damage;

    if (health <=0)
    {

         Die();
    }
        }
    void Die()
        {

            Destroy(gameObject);
        }
}
