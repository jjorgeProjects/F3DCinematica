using UnityEngine;

public class CirculinConRB : MonoBehaviour
{
    Rigidbody2D rigidbody2;

    float vx;
    float vy;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigidbody2 = GetComponent<Rigidbody2D>();
        vx = 5.0f;
        vy = 0.0f;
        rigidbody2.linearVelocityX = vx;
        rigidbody2.linearVelocityY = vy;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void FixedUpdate()
    {
       
    }
}
