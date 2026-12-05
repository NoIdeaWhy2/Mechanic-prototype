using UnityEngine;


public class EnemyShield : MonoBehaviour
{
    public Transform shield;
    public Transform gun;

    public bool isBlocking = false;
    public float attackTime = 6f;
    public float blocktime = 1f;

    private float timer;



    void Start()
    {
        timer = attackTime; 
    }


    void Update()
    {
        timer -= Time.deltaTime;

        if (timer <= 0)
        {
            isBlocking = !isBlocking;

            Vector3 temp = shield.localPosition;
            shield.localPosition = gun.localPosition;
            gun.localPosition = temp; 



            if (isBlocking)
            {
                timer = blocktime;
            }
            else
            {
                timer = attackTime;
            }
        }
        }
        }
