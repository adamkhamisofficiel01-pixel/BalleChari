using UnityEngine;

// Défense active : blocage, saut, et posture au sol après un tacle.
public partial class MatchManager
{
    // Renvoie true si le joueur est occupé par un geste défensif.
    bool Defend(Footballer p, PlayerCommand cmd, float speed)
    {
        if (p.keeper) return false;
        // Une passe de son équipe en vol compte comme "à nous" : on ne contre pas son coéquipier.
        bool ourBall = Owner != null ? Owner.team == p.team : lastKicker != null && lastKicker.team == p.team;
        if (!ourBall && Time.time >= p.defendReady)
        {
            if (cmd.block) { p.blockUntil = Time.time + config.blockTime; p.kickAt = Time.time; p.defendReady = Time.time + config.defendCooldown; }
            else if (cmd.jump) { p.jumpUntil = Time.time + config.jumpTime; p.defendReady = Time.time + config.defendCooldown; }
        }
        Vector3 toBall = Ball.position - p.transform.position; toBall.y = 0;

        if (Time.time < p.blockUntil && !ourBall)
        {
            p.Move(cmd.move, speed * 0.3f);
            p.facing = toBall.normalized;
            p.transform.localScale = new Vector3(1.6f, 0.85f, 1.1f);
            Vector3 v = Ball.isKinematic ? Vector3.zero : Ball.linearVelocity;
            if (Owner == null && toBall.magnitude < 1.6f && v.magnitude > 6f && Vector3.Dot(v, toBall) < 0)
                Deflect(p, Vector3.Reflect(v, p.facing) * 0.5f);
            return true;
        }
        if (Time.time < p.jumpUntil)
        {
            p.Move(cmd.move, speed * 0.6f);
            if (Owner == null && toBall.magnitude < 1.4f && Ball.position.y > 0.5f)   // coup de tête
                Deflect(p, new Vector3(Dir(p.team), 0.1f, Random.Range(-0.3f, 0.3f)).normalized * 12f);
            return true;
        }
        return false;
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
