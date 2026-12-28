using UnityEngine;

public class Footballer : MonoBehaviour
{
    public int team;
    public bool keeper;
    public Vector3 home;
    public Vector3 facing;
    public Rigidbody body;

    public float lungeUntil, stunUntil;
    public bool lunging;
    public float speedMul = 1f, shotMul = 1f;
    public float dodgeUntil, skillReady;

    public void Move(Vector3 dir, float speed)
    {
        body.linearVelocity = dir * speed;
        if (dir.sqrMagnitude > 0.01f) facing = dir.normalized;
    }
}
