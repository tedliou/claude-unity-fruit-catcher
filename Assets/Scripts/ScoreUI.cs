using TMPro;
using UnityEngine;

// 把分數、生命與 Game Over 顯示在畫面上。
public class ScoreUI : MonoBehaviour
{
    [SerializeField] TMP_Text scoreText;
    [SerializeField] TMP_Text livesText;
    [SerializeField] TMP_Text gameOverText;

    public void ShowScore(int score)
    {
        scoreText.text = "Score: " + score;
    }

    public void ShowLives(int lives)
    {
        livesText.text = "Lives: " + lives;
    }

    public void ShowGameOver(int finalScore)
    {
        gameOverText.text = "GAME OVER\nScore: " + finalScore + "\nPress R to restart";
        gameOverText.gameObject.SetActive(true);
    }

    public void HideGameOver()
    {
        gameOverText.gameObject.SetActive(false);
    }
}
