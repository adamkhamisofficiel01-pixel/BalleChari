using UnityEngine;

public class Footballer : MonoBehaviour
{
    public int team;
    public bool keeper;
    public Vector3 home;
    public Vector3 facing;
    public Rigidbody body;

    public float lungeUntil, stunUntil;
    public bool lunging, joga, acroBack;
    public float acroUntil;
    public float kickAt = -9f, stamina = 1f, juggleUntil;
    public float blockUntil, jumpUntil, downUntil, defendReady, tackleReady;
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
        // Accélération, freinage et pivots vifs ; les gestes rapides restent instantanés.
        Vector3 wanted = dir * speed, now = body.linearVelocity;
        now.y = 0;
        float rate = wanted.sqrMagnitude < 0.01f || Vector3.Dot(now, wanted) < 0 ? 75f : 45f;
        body.linearVelocity = speed >= 9.5f ? wanted : Vector3.MoveTowards(now, wanted, rate * Time.fixedDeltaTime);
        if (dir.sqrMagnitude > 0.01f) facing = dir.normalized;
    }
}
