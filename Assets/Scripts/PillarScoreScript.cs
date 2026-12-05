using UnityEngine.Events;
using UnityEngine;


public class ScoreAddScript : MonoBehaviour
{
    public int scoreValue;
    public UnityEvent scoreIncrement;

    private void Start()
    {
        scoreIncrement.AddListener(GameObject.FindGameObjectWithTag("GameController").GetComponent<GameManagerScript>().IncrementScore);
        scoreIncrement.AddListener(GameObject.FindGameObjectWithTag("UIScore").GetComponent<ScoreIncrementScript>().UpdateScore);
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.name == "Link")
        {
            scoreIncrement.Invoke();
        }
    }
}
