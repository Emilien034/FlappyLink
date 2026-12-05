using UnityEngine;

public class FlyingScript : MonoBehaviour
{
    public int jumpForce;

    Rigidbody2D rigidBody;

    void Start()
    {
        rigidBody = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (Input.GetKey("space"))
        {
            rigidBody.linearVelocityY = jumpForce;
        }
    }
}
