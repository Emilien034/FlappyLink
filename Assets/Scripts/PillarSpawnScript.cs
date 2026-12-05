using UnityEngine;

public class PillarSpawnScript : MonoBehaviour
{
    float time = 0f;

    public GameObject pillars;

    void SpawnPillar()
    {
        Instantiate(pillars, new Vector3(transform.position.x, Random.Range(-2, 2), transform.position.z), transform.rotation);
    }

    void Update()
    {
        time += Time.deltaTime;
        if (time >= 2)
        {
            time = 0f;
            SpawnPillar();
        }
    }
}
