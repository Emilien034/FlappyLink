using TMPro;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class ScoreIncrementScript : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    GameManagerScript gameController;

    private void Start()
    {
        gameController = GameObject.FindGameObjectWithTag("GameController").GetComponent<GameManagerScript>();
    }

    public void UpdateScore()
    {
        scoreText.text = gameController.score.ToString();
    }
}
