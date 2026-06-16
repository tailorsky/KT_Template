using UnityEngine;

public class Pusher : MonoBehaviour
{
    [Header("Movement")]
    public Vector3 direction = Vector3.right;
    public float distance = 3f;
    public float extendSpeed = 15f;
    public float retractSpeed = 5f;
    public float pauseDuration = 1f;

    private Vector3 startPos;
    private Vector3 endPos;
    private float pauseTimer;
    private bool extending = true;
    private bool pausing = false;

    void Start()
    {
        startPos = transform.position;
        endPos = startPos + direction.normalized * distance;
    }

    void Update()
    {
        if (pausing)
        {
            pauseTimer += Time.deltaTime;
            if (pauseTimer >= pauseDuration)
            {
                pauseTimer = 0f;
                pausing = false;
            }
            return;
        }

        if (extending)
        {
            transform.position = Vector3.MoveTowards(transform.position, endPos, extendSpeed * Time.deltaTime);
            if (Vector3.Distance(transform.position, endPos) < 0.01f)
            {
                extending = false;
                pausing = true;
            }
        }
        else
        {
            transform.position = Vector3.MoveTowards(transform.position, startPos, retractSpeed * Time.deltaTime);
            if (Vector3.Distance(transform.position, startPos) < 0.01f)
            {
                extending = true;
                pausing = true;
            }
        }
    }
}