using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// 管理分數與生命。命用完就 Game Over，按 R 重新載入場景。
public class GameManager : MonoBehaviour
{
    [SerializeField] int startLives = 3;
    [SerializeField] ScoreUI scoreUI;
    [SerializeField] SoundEffects soundEffects;

    int score;
    int lives;
    bool isGameOver;

    public bool IsGameOver => isGameOver;

    void Start()
    {
        lives = startLives;
        scoreUI.ShowScore(score);
        scoreUI.ShowLives(lives);
        scoreUI.HideGameOver();
    }

    void Update()
    {
        if (!isGameOver)
        {
            return;
        }

        Keyboard keyboard = Keyboard.current;
        if (keyboard != null && keyboard.rKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    public void AddScore(int points)
    {
        if (isGameOver)
        {
            return;
        }

        score += points;
        scoreUI.ShowScore(score);
    }

    public void LoseLife()
    {
        if (isGameOver)
        {
            return;
        }

        lives -= 1;
        scoreUI.ShowLives(lives);

        if (lives <= 0)
        {
            isGameOver = true;
            scoreUI.ShowGameOver(score);
            soundEffects.PlayGameOver();
        }
    }
}
