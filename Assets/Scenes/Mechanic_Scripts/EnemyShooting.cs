using UnityEngine;

public class EnemyShooting : MonoBehaviour
{
    public Transform firepoint;
    public GameObject bulletprefab;
    public float fireRate = 2f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        InvokeRepeating("Shoot", 2f, fireRate);
    }
    void Shoot()
    { 
        

      Instantiate(bulletprefab, firepoint.position, firepoint.rotation); 
        
    }

    
}
