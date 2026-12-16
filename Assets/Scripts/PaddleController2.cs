using UnityEngine;

public class PaddleController2 : MonoBehaviour 
{
    public float speed = 8f;

    private void Update()
    {
        float move = 0f;
        if (Input.GetKey(KeyCode.W)) move += 1f;
        if (Input.GetKey(KeyCode.S)) move -= 1f;
        transform.Translate(Vector2.up * move * speed * Time.deltaTime);
        transform.position = new Vector2(transform.position.x, Mathf.Clamp(transform.position.y, -4f, 4f));
    }

}
