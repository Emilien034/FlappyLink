using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManagerScript : MonoBehaviour
{
    [SerializeField] private GameObject gameOverUI;
    [SerializeField] private GameObject startUI;
    public int score;
    
    
    public void IncrementScore()
    {
        score++;
    }
    void Start()
    {
        Time.timeScale = 0;
        gameOverUI.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKey("space") && Time.timeScale == 0)
        {
            Time.timeScale = 1;
            startUI.SetActive(false);
        }
    }

    public void EndGame()
    {
        Time.timeScale = 0;
        gameOverUI.SetActive(true);
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
