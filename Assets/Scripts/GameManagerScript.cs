using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManagerScript : MonoBehaviour
{
    [SerializeField] private GameObject gameOverUI;
    public int score;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void IncrementScore()
    {
        score++;
    }
    void Start()
    {
        gameOverUI.SetActive(false);
    }

    public void EndGame()
    {
        gameOverUI.SetActive(true);
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
