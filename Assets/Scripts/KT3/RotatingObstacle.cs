// RotatingObstacle.cs — вращающаяся штука (крест, лопасти)
using UnityEngine;

public class RotatingObstacle : MonoBehaviour
{
    public float rotateSpeed = 90f;
    public Vector3 axis = Vector3.up;

    void Update()
    {
        transform.Rotate(axis * rotateSpeed * Time.deltaTime);
    }
}