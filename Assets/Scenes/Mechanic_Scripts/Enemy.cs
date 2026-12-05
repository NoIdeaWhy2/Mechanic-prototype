using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int health = 100;
    public EnemyShield enemyShield;
    public void TakeDamage(int damage)
    {
        if (enemyShield.isBlocking)
        {
            return;

        }
        health -= damage;

        if (health <= 0)
        {
            Die();

        }

    }

    void Die () 
    {
        Destroy(gameObject); 
    }
    
}