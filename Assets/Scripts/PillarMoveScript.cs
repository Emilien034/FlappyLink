using UnityEngine;

public class PillarMoveScript : MonoBehaviour
{
    public float pillarSpeed;

    void Update()
    {
        transform.position += Vector3.left * (pillarSpeed * Time.deltaTime);

        if (transform.position.x <= -11)
        {
            Destroy(gameObject);
        }
    }
}
