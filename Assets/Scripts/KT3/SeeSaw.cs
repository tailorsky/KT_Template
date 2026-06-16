// SeeSaw.cs — качели
using UnityEngine;

public class SeeSaw : MonoBehaviour
{
    public float maxAngle = 30f;
    public float speed = 2f;

    void Update()
    {
        float angle = Mathf.Sin(Time.time * speed) * maxAngle;
        transform.localRotation = Quaternion.Euler(0f, 0f, angle);
    }
}