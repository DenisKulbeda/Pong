using UnityEngine;
using UnityEngine.UI;

public class ScoreUI : MonoBehaviour
{
    public int scoreLeft = 0;
    public int scoreRight = 0;
    public Text scoreText;
    public bool isGameOver = false;
    public BallReset ball;

    void Start()
    {
        if (scoreText == null)
        {
            scoreText = GameObject.Find("Text").GetComponent<Text>();
        }
        UpdateText();
    }

    public void AddPoint(bool isLeft)
    {
        if (isGameOver) return;
        if (isLeft) scoreLeft++;
        else scoreRight++;

        UpdateText();
        Debug.Log($"Счет : {scoreLeft} : {scoreRight}");

        if (scoreLeft >= 5 || scoreRight >= 5)
        {
            isGameOver = true;
            string winner = scoreLeft >= 5 ? "Левый игрок" : "Правый игрок";
            scoreText.text = winner + " победитель! Нажмите R для рестарта";
            Debug.Log(winner + " победитель! Нажмите R для рестарта");
            if (ball != null) ball.StopBall();
        }
    }

    void Update()
    {
        if (isGameOver && Input.GetKeyDown(KeyCode.R))
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(
                UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
        }
    }

    void UpdateText()
    {
        scoreText.text = scoreLeft + ":" + scoreRight;
    }
}
