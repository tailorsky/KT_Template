using UnityEngine;

public class CollisionRelay : MonoBehaviour
{
    private Pendulum pendulum;

    void Start()
    {
        pendulum = GetComponentInParent<Pendulum>();
    }

    void OnCollisionEnter(Collision col)
    {
        pendulum.OnChildCollisionEnter(col);
    }

    void OnCollisionExit(Collision col)
    {
        pendulum.OnChildCollisionExit(col);
    }
}