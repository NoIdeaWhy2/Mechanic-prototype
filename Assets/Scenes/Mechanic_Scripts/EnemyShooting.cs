using UnityEngine;

public class EnemyShooting : MonoBehaviour
{
    public Transform firepoint;
    public GameObject bulletprefab;
    public float fireRate = 2f;
    public EnemyShield enemyShield;
    public float shootingRange = 10f;
    private EnemyMovement enemyMovement;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        enemyShield = GetComponent<EnemyShield>();
        enemyMovement = GetComponent<EnemyMovement>();
        InvokeRepeating("Shoot", 2f, fireRate);
    }
    void Shoot()
    {

        if (enemyShield.isBlocking)
        {
            return;
        }

        if (enemyMovement.player == null)
        {
            return;
        }

        float distance = Vector2.Distance(
            transform.position,
            enemyMovement.player.position);

        if (distance <= shootingRange)
        {
            Instantiate(bulletprefab,
                firepoint.position, firepoint.rotation);
        }
    }

}

    

