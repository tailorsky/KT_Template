using UnityEngine;

public class Pendulum : MonoBehaviour
{
    public float maxAngle = 45f;
    public float speed = 1.5f;
    public bool swingX = false;
    public bool swingY = false;
    public bool swingZ = true;
    public bool invert = false;

    private Quaternion startRotation;
    private Matrix4x4 lastMatrix;
    private Rigidbody rb;
    private Rigidbody playerRb;

    void Start()
    {
        startRotation = transform.localRotation;
        lastMatrix = transform.localToWorldMatrix;
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        float angle = Mathf.Sin(Time.time * speed) * maxAngle;
        if (invert) angle = -angle;
        float x = swingX ? angle : 0f;
        float y = swingY ? angle : 0f;
        float z = swingZ ? angle : 0f;

        Quaternion newRotation = startRotation * Quaternion.Euler(x, y, z);

        if (rb != null)
            rb.MoveRotation(transform.parent != null
                ? transform.parent.rotation * newRotation
                : newRotation);
        else
            transform.localRotation = newRotation;

        if (playerRb != null)
        {
            // переводим позицию игрока из прошлого пространства маятника в новое
            Vector3 localPos = lastMatrix.inverse.MultiplyPoint3x4(playerRb.position);
            Vector3 newWorldPos = transform.localToWorldMatrix.MultiplyPoint3x4(localPos);
            playerRb.MovePosition(newWorldPos);
        }

        lastMatrix = transform.localToWorldMatrix;
    }

    public void OnChildCollisionEnter(Collision col)
    {
        if (col.gameObject.CompareTag("Player"))
            playerRb = col.gameObject.GetComponent<Rigidbody>();
    }

    public void OnChildCollisionExit(Collision col)
    {
        if (col.gameObject.CompareTag("Player"))
            playerRb = null;
    }
}