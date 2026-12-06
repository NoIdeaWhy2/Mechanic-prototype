using UnityEngine;

public class MobileControls : MonoBehaviour
{
    public void MoveLeft()
    {
        Robotmovement.mobileDirection = -1f;
        Debug.Log("Left button pressed");
    }

    public void MoveRight()
    {
        Robotmovement.mobileDirection = 1f;
    }

    public void StopMoving()
    {
        Robotmovement.mobileDirection = 0f;
    }

    public void ShootButton()
    {
        Weapon weapon = FindFirstObjectByType<Weapon>();

        if (weapon != null)
        {
            weapon.Shoot();
        }
    }
    public void BlockButton()
    {
        ShieldController shield = FindFirstObjectByType<ShieldController>();

        if (shield != null)
        {
            shield.ToggleBlock();
        }
    }
    void OnDisable()
    {
        Robotmovement.mobileDirection = 0f;
    }
}