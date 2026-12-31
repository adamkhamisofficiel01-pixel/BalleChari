using UnityEngine;

// Défense active : blocage, saut, et posture au sol après un tacle.
public partial class MatchManager
{
    // Le contre est déclenché par le tir adverse (voir AutoBlock) : aucune touche.
    bool Defend(Footballer p, PlayerCommand cmd, float speed)
    {
        if (p.keeper || Time.time >= p.blockUntil) return false;
        Vector3 toBall = Ball.position - p.transform.position; toBall.y = 0;
        p.Move(cmd.move, speed * 0.3f);
        p.facing = toBall.normalized;
        p.transform.localScale = new Vector3(1.4f, 0.9f, 1.1f);
        Vector3 v = Ball.isKinematic ? Vector3.zero : Ball.linearVelocity;
        if (Owner == null && toBall.magnitude < 1.6f && Ball.position.y < 1.2f && v.magnitude > 6f && Vector3.Dot(v, toBall) < 0)
            Deflect(p, Vector3.Reflect(v, p.facing) * 0.5f);   // contre du pied ou de la jambe
        return true;
    }

    void AutoBlock(Footballer shooter, Vector3 dir)
    {
        foreach (var p in players)
        {
            if (p.team == shooter.team || p.keeper || Time.time < p.stunUntil || Time.time < p.defendReady) continue;
            Vector3 rel = p.transform.position - shooter.transform.position; rel.y = 0;
            float along = Vector3.Dot(rel, dir);
            if (along < 0 || along > 14f || (rel - dir * along).magnitude > config.autoBlockRange) continue;
            if (Random.value > config.autoBlockChance) continue;
            p.blockUntil = Time.time + config.blockTime;
            p.defendReady = Time.time + config.defendCooldown;
            p.kickAt = Time.time;
        }
    }

    void Deflect(Footballer p, Vector3 velocity)
    {
        Ball.linearVelocity = velocity;
        lastKicker = p; kickedAt = Time.time;
        p.blockUntil = 0;
        style[p.team].Add(10);
    }

    // Hauteur du saut et inclinaison pendant la glissade puis le relevé.
    void Pose(Footballer p)
    {
        float air = Mathf.Max(p.jumpUntil, p.acroUntil);
        float jump = Time.time < air ? Mathf.Sin((1 - (air - Time.time) / config.jumpTime) * Mathf.PI) * 1.2f : 0;
        // Glissade : le corps descend au sol, pieds en avant.
        if (p.lunging || Time.time < p.downUntil) jump = -0.55f * (p.lunging ? 1f : Mathf.Clamp01((p.downUntil - Time.time) / config.tackleStun * 1.6f));
        var pos = p.body.position;
        if (Mathf.Abs(pos.y - 1 - jump) > 0.01f) { pos.y = 1 + jump; p.body.position = p.transform.position = pos; }
        float tilt = p.lunging ? -70f : -70f * Mathf.Clamp01((p.downUntil - Time.time) / config.tackleStun * 1.6f);
        if (p.acroBack && Time.time < p.acroUntil) tilt = -100f;
        p.transform.rotation = Mathf.Abs(tilt) > 0.5f ? Quaternion.LookRotation(p.facing) * Quaternion.Euler(tilt, 0, 0) : Quaternion.identity;
    }
}
