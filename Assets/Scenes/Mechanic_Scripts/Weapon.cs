using UnityEngine;

public class Weapon : MonoBehaviour
{
    public Transform firePoint;
    public GameObject bulletprefab;
    public ShieldController shieldController;

    public void Shoot()
    {
        if (!shieldController.isBlocking)
        {
            Instantiate(bulletprefab, firePoint.position, firePoint.rotation);
        }
    }
}