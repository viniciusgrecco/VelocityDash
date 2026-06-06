using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 10f;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector2 joy = MobileJoystick.Direction;
        if (joy.sqrMagnitude > 0.01f) { h = joy.x; v = joy.y; }

        rb.linearVelocity = new Vector3(h * speed, rb.linearVelocity.y, v * speed);
    }

    void Update()
    {
        if (transform.position.y < -5f)
            SceneManager.LoadScene("GameOver");
    }
}