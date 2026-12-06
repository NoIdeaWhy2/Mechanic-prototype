using UnityEngine;

public class Robotmovement : MonoBehaviour
{
    public float speed = 5f;
    private float direction = 0f;
    private Rigidbody2D player;
    public static float mobileDirection = 0f;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        direction = Input.GetAxis("Horizontal");
       
        if (mobileDirection != 0f)
        {
            direction = mobileDirection;
        }

        if (direction > 0f) {
            player.linearVelocity = new Vector2(direction * speed, player.linearVelocity.y);
        } 
        else if(direction < 0f){
            player.linearVelocity = new Vector2(direction * speed, player.linearVelocity.y);
        }
        else
        {
            player.linearVelocity = new Vector2(0, player.linearVelocity.y);
        }
    }
}
