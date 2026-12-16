using UnityEngine;

public class BallReset : MonoBehaviour
{
    public float speed = 5f;
    public float speedUp = 1.05f;
    public float maxSpeed = 15f;

    private float currentSpeed;
    private Vector2 startPos;

    void Start()
    {
        startPos = transform.position;
        currentSpeed = speed;
        ResetBall();
    }

    public void ResetBall()
    {
        transform.position = startPos;
        currentSpeed = speed;

        float angle = Random.Range(25f, 65f);
        if (Random.value < 0.5f) angle = -angle;
        if (Random.value < 0.5f) angle = 180f - angle;

        Vector2 dir = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad));
        GetComponent<Rigidbody2D>().linearVelocity = dir * currentSpeed;
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        if (!other.gameObject.name.StartsWith("Player")) return;

        Rigidbody2D rb = GetComponent<Rigidbody2D>();

        currentSpeed = Mathf.Min(currentSpeed * speedUp, maxSpeed);
        rb.linearVelocity = rb.linearVelocity.normalized * currentSpeed;
    }

    public void StopBall()
    {
        GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
    }
}