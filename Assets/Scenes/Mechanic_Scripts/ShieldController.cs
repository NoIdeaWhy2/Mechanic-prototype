using UnityEngine;

public class ShieldController : MonoBehaviour
{
    public Transform shield;
    public Transform gun;
    public bool isBlocking = false;

    public void ToggleBlock()
    {
        isBlocking = !isBlocking;

        Vector3 position = shield.localPosition;

        shield.localPosition = gun.localPosition;

        gun.localPosition = position;
    }
}