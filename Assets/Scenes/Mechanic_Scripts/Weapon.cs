using UnityEngine;

public class Weapon : MonoBehaviour
{

    public Transform firePoint;
    public GameObject bulletprefab;
    public ShieldController shieldController; 
    // Update is called once per frame
    void Update()
    {
        if (Input.GetButtonDown("Fire1") && !shieldController.isBlocking)
        {
            Shoot();
        }
    }

    void Shoot ()
    {
        Instantiate(bulletprefab, firePoint.position, firePoint.rotation);
    }
}
