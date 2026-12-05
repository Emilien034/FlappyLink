using UnityEngine;

public class FlyingScript : MonoBehaviour
{
    public int jumpForce;

    GameManagerScript gameController;

    Rigidbody2D rigidBody;

    void Start()
    {
        rigidBody = GetComponent<Rigidbody2D>();
        gameController = GameObject.FindGameObjectWithTag("GameController").GetComponent<GameManagerScript>();
    }

    void Update()
    {
        if (Input.GetKey("space"))
        {
            rigidBody.linearVelocityY = jumpForce;
        }

        if (transform.position.x <= -11)
        {
            gameController.EndGame();
        }
    }
}
