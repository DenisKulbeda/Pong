using UnityEngine;

public class GoalZone : MonoBehaviour
{
    public ScoreUI ui;
    public bool isLeft;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (ui.isGameOver) return;
        ui.AddPoint(isLeft);
        other.GetComponent<BallReset>().ResetBall();
    }
}
