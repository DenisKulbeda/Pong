using UnityEngine;

public class PaddleController : MonoBehaviour
{
    public float speed = 8f;

    void Update()
    {
        float move = 0f; 
        if (Input.GetKey(KeyCode.UpArrow)) move += 1f;
        if (Input.GetKey(KeyCode.DownArrow)) move -= 1f;

        //Vector2 nect = transform.position + Vector3.up * move * speed * Time.deltaTime;
       // next.y = Mathf.Clamp(next.y, -4f, 4f);
        //GetComponent<Rigidbody2D>().MovePosition(next);
        transform.Translate(Vector2.up * move * speed * Time.deltaTime);
        transform.position = new Vector2(transform.position.x, Mathf.Clamp(transform.position.y, -4f, 4f));
    }
}