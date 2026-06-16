using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    public Vector3 moveDirection = Vector3.right;
    public float distance = 4f;
    public float speed = 3f;

    private Vector3 startPos;
    private Vector3 lastPos;
    private Rigidbody rb;
    private Rigidbody playerRb;

    void Start()
    {
        startPos = transform.position;
        lastPos = transform.position;
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        float offset = Mathf.Sin(Time.time * speed) * distance;
        Vector3 newPos = startPos + moveDirection.normalized * offset;

        rb.MovePosition(newPos);

        // дельта движения платформы за этот кадр
        Vector3 delta = newPos - lastPos;

        if (playerRb != null)
            playerRb.MovePosition(playerRb.position + delta);

        lastPos = newPos;
    }

    void OnCollisionEnter(Collision col)
    {
        if (col.gameObject.CompareTag("Player"))
            playerRb = col.gameObject.GetComponent<Rigidbody>();
    }

    void OnCollisionExit(Collision col)
    {
        if (col.gameObject.CompareTag("Player"))
            playerRb = null;
    }
}