using UnityEngine;

// Enceinte commune aux 10 terrains : grillage visible et ballon toujours retenu.
public partial class MatchManager
{
    const float FenceHeight = 4f, GoalHeight = 2.4f, BallRadius = 0.3f;

    // Grillage au fond et derrière les buts ; côté caméra, la barrière reste invisible.
    void BuildFence()
    {
        float x = config.length / 2 + 0.25f, z = config.width / 2 + 0.25f, goal = config.goalWidth / 2;
        for (float i = -x; i <= x; i += 1.5f) Wire(new Vector3(i, 1, z), new Vector3(0.05f, FenceHeight - 1, 0.05f));
        for (float h = 2f; h <= FenceHeight; h += 1f)
            Wire(new Vector3(-x, h, z), new Vector3(x * 2, 0.04f, 0.04f), true);
        foreach (int s in new[] { -1, 1 })
        {
            for (float i = -z; i <= z; i += 1.5f)
            {
                float bottom = Mathf.Abs(i) < goal ? GoalHeight : 1f;   // l'ouverture du but reste libre
                Wire(new Vector3(s * x, bottom, i), new Vector3(0.05f, FenceHeight - bottom, 0.05f));
            }
            Wire(new Vector3(s * x, FenceHeight, 0), new Vector3(0.06f, 0.06f, z * 2));
        }
    }

    void Wire(Vector3 basePoint, Vector3 size, bool alongX = false)
    {
        var center = basePoint + (alongX ? Vector3.right * size.x / 2 : Vector3.up * size.y / 2);
        var go = Factory.Shape(PrimitiveType.Cube, "Grillage", center, size, new Color(0.3f, 0.32f, 0.35f));
        Destroy(go.GetComponent<Collider>());
    }

    // Filet de sécurité : le ballon ne peut sortir ni sur les côtés, ni par le haut.
    void Contain()
    {
        Vector3 pos = Ball.position, v = Ball.isKinematic ? Vector3.zero : Ball.linearVelocity;
        bool inGoal = Mathf.Abs(pos.z) < config.goalWidth / 2 - 0.2f && pos.y < GoalHeight - 0.2f;
        float maxX = config.length / 2 + (inGoal ? 2.2f : -BallRadius), maxZ = config.width / 2 - BallRadius;
        float maxY = FenceHeight - BallRadius;
        bool hit = false;
        if (Mathf.Abs(pos.x) > maxX) { v.x = -Mathf.Sign(pos.x) * Mathf.Abs(v.x) * 0.7f; pos.x = Mathf.Sign(pos.x) * maxX; hit = true; }
        if (Mathf.Abs(pos.z) > maxZ) { v.z = -Mathf.Sign(pos.z) * Mathf.Abs(v.z) * 0.7f; pos.z = Mathf.Sign(pos.z) * maxZ; hit = true; }
        if (pos.y > maxY) { v.y = -Mathf.Abs(v.y) * 0.5f; pos.y = maxY; hit = true; }
        if (pos.y < BallRadius - 0.1f) { v.y = Mathf.Abs(v.y) * 0.5f; pos.y = BallRadius; hit = true; }
        if (!hit) return;
        Ball.position = Ball.transform.position = pos;
        if (Ball.isKinematic) return;
        Ball.linearVelocity = v;
        features.ForEach(f => f.WallBounce());
    }
}
