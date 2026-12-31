using UnityEngine;

// Sprint, fatigue, centre, tacle debout et pressing.
public partial class MatchManager
{
    float RunSpeed(Footballer p, PlayerCommand c, float baseSpeed)
    {
        bool sprint = c.sprint && c.move.sqrMagnitude > 0.1f && p.stamina > 0.05f;
        p.stamina = Mathf.Clamp01(p.stamina + Time.fixedDeltaTime * (sprint ? -1f / config.sprintDuration : 1f / config.recoverDuration));
        if (p.keeper) return baseSpeed;
        return baseSpeed * (sprint ? config.sprintFactor : config.runFactor) * (c.auto ? config.pressSpeed : 1f);
    }

    // Centre : ballon levé vers le coéquipier le plus avancé.
    void Cross(Footballer p)
    {
        Vector3 target = new Vector3(Dir(p.team) * config.length * 0.36f, 0, 0);
        float best = float.MinValue;
        foreach (var mate in players)
        {
            if (mate.team != p.team || mate == p || mate.keeper) continue;
            float score = mate.transform.position.x * Dir(p.team);
            if (score > best && score > 0) { best = score; target = mate.transform.position + mate.body.linearVelocity * 0.8f; }   // dans la course
        }
        Vector3 to = target - p.transform.position; to.y = 0;
        Release(p);
        Ball.position = p.transform.position + to.normalized * 1.2f + Vector3.down * 0.7f;
        Ball.linearVelocity = to.normalized * Mathf.Clamp(to.magnitude * 0.95f, 8f, 20f) + Vector3.up * 6.5f;
    }

    // Tacle debout : coup de pied court, sans glissade.
    void StandTackle(Footballer p)
    {
        if (Time.time < p.tackleReady) return;
        p.tackleReady = Time.time + 0.7f;
        p.kickAt = Time.time;
        Vector3 d = Ball.position - p.transform.position; d.y = 0;
        float reach = config.standReach * (Owner != null && Owner.joga ? config.jogaProtect : 1f);
        if (Owner != null && Owner.team != p.team && !Owner.keeper && d.magnitude < reach && Time.time >= Owner.dodgeUntil)
        {
            Owner.stunUntil = Time.time + 0.4f;
            Owner = p; takenAt = Time.time;
            style[p.team].Add(8);
            if (p == controlled) keyboard.Clear(); else if (p == controlled2) keyboard2.Clear();
        }
        else p.stunUntil = Time.time + 0.25f;
    }

    // Classique : Pressing + Sprint va chercher le ballon. Tactique : tout est manuel.
    PlayerCommand Press(Footballer p, PlayerCommand c)
    {
        if (settings.defenseMode != 0 || !c.press || p.keeper) return c;
        if (Owner != null && Owner.team == p.team) return c;
        Vector3 to = (Owner != null ? Owner.transform.position + Owner.facing * 0.8f : Ball.position) - p.transform.position; to.y = 0;
        if (to.magnitude > config.pressRange) return c;
        c.move = Vector3.Lerp(c.move, Vector3.ClampMagnitude(to, 1f), config.pressBlend);
        c.auto = c.sprint;
        if (c.sprint && Owner != null && HeldTime > config.protectTime && Time.time >= p.tackleReady &&
            Vector3.Distance(p.transform.position, Ball.position) < config.standReach)
        {
            StandTackle(p);
            p.tackleReady = Time.time + config.pressTackleDelay;
        }
        return c;
    }
}
