using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float runSpeed = 10f;
    public float mouseSensitivity = 2f;
    public float jumpForce = 5f;

    private Rigidbody rb;
    private float pitch;
    private bool isGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        Cursor.lockState = CursorLockMode.Locked;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
    }

    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        transform.Rotate(0f, mouseX, 0f);
        pitch -= mouseY;
        pitch = Mathf.Clamp(pitch, -80f, 80f);
        Camera.main.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);

        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        float speed = Input.GetKey(KeyCode.LeftShift) ? runSpeed : moveSpeed;

        if (h != 0 || v != 0)
        {
            Vector3 move = (transform.forward * v + transform.right * h).normalized * speed;
            move.y = rb.linearVelocity.y;
            rb.linearVelocity = move;
        }
        else
        {
            // нет ввода — сразу останавливаем горизонтальную скорость
            rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f);
        }

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
    }

    void OnCollisionStay(Collision col) => isGrounded = true;
    void OnCollisionExit(Collision col) => isGrounded = false;
}