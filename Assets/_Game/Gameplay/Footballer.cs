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

    // Empêche de sortir du terrain (notamment par l'ouverture des buts).
    public void KeepInside(float halfX, float halfZ)
    {
        var pos = body.position;
        float x = Mathf.Clamp(pos.x, -halfX, halfX), z = Mathf.Clamp(pos.z, -halfZ, halfZ);
        if (x == pos.x && z == pos.z) return;
        body.position = transform.position = new Vector3(x, pos.y, z);
    }

    public void Move(Vector3 dir, float speed)
    {
        body.linearVelocity = dir * speed;
        if (dir.sqrMagnitude > 0.01f) facing = dir.normalized;
    }
}
