using UnityEngine;

public class FallPlatform : MonoBehaviour
{
    public float fallDelay = 0.5f;
    public float respawnTime = 3f;

    private Vector3 startPos;
    private Rigidbody rb;
    private bool falling = false;

    void Start()
    {
        startPos = transform.position;
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
    }

    void OnCollisionEnter(Collision col)
    {
        if (col.gameObject.CompareTag("Player") && !falling)
            Invoke(nameof(Fall), fallDelay);
    }

    void Fall()
    {
        falling = true;
        rb.isKinematic = false;
        Invoke(nameof(Respawn), respawnTime);
    }

    void Respawn()
    {
        falling = false;
        rb.isKinematic = true;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        transform.position = startPos;
        transform.rotation = Quaternion.identity;
    }
}