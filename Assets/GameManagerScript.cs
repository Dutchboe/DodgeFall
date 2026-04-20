using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManagerScript : MonoBehaviour
{
    public static GameManagerScript instance;
    public bool isGameOver = false;
    public TextMeshProUGUI scoreText;
    public float score = 0;

    public GameObject GameOverPanel;
    public TextMeshProUGUI finalScoreText;

    void Awake()
    {
        instance = this;
    }

    public void GameOver()
    {
        if (isGameOver) return;

        isGameOver = true;
        GameOverPanel.SetActive(true);
        finalScoreText.text = "Score: " + Mathf.FloorToInt(score);
        finalScoreText.gameObject.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    public void Quit()
    {
        Application.Quit();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()    
    {
        GameOverPanel.SetActive(false);
        finalScoreText.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (!isGameOver)
        {
            score += Time.deltaTime;
            scoreText.text = "Score: " + Mathf.FloorToInt(score);
        }
    }
}
