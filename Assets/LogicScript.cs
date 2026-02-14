using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class LogicScript : MonoBehaviour
{
    public int playerScore;
    public Text scoreText;
    public Text highScoreText;
    public int highScore;
    public GameObject gameOverScreen;
    public GameObject instructions;
    public bool IsGameOver = false;

    [ContextMenu("Increase Score")]
    public void AddScore(int scoreToAdd)
    {
        playerScore += scoreToAdd;
        scoreText.text = playerScore.ToString();
    }
    void Start()
    {
        Time.timeScale = 0;
        instructions.SetActive(true);
        highScore = PlayerPrefs.GetInt("HighScore", 0);
        highScoreText.text = "High Score: " + highScore.ToString();
    }
    void Update()
    {
        StartGame();
        RestarWithEnter();
        ResetScore();
        LoadMenuScene();
    }
    public void LoadMenuScene()
    {
        if (Time.timeScale == 0 && Input.GetKeyDown(KeyCode.Escape))
        {
            SceneManager.LoadScene("MenuScene");
        }
    }
    public void StartGame()
    {
        if (Time.timeScale == 0 && Input.GetKeyUp(KeyCode.Space) && !IsGameOver)
        {
            Time.timeScale = 1;
            instructions.SetActive(false);
        }
    }
    public void RestarWithEnter()
    {
        if (Time.timeScale == 0 && Input.GetKeyUp(KeyCode.Return))
        {
            RestartGame();
        }
    }
    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void GameOver()
    {
        IsGameOver = true;
        gameOverScreen.SetActive(true);
        Time.timeScale = 0;

        if (playerScore > highScore)
        {
            highScore = playerScore;
            PlayerPrefs.SetInt("HighScore", highScore);
            PlayerPrefs.Save();
        }
        highScoreText.text = "High Score: " + highScore.ToString();
    }
    public void ResetScore()
    {
        if (IsGameOver && Input.GetKeyUp(KeyCode.R))
        {
            PlayerPrefs.SetInt("HighScore", 0);
            PlayerPrefs.Save();
        }
    }
}
