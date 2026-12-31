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

    int Mode(Footballer p) => p == controlled2 ? settings.defense2 : settings.defense1;

    bool Attacking(int team, Footballer p)
    {
        if (Owner != null) return Owner.team == team;
        if (lastKicker != null && lastKicker.team == team) return true;
        return p != null && Vector3.Distance(p.transform.position, Ball.position) < 4f;
    }

    float PassSpeed(float reach, float power, int mode)
    {
        float free = Mathf.Lerp(12f, config.passMaxSpeed, power);
        if (mode == 0 || reach <= 0) return free;
        // Courte et tendue ou appuyée : la vitesse d'arrivée suit la jauge.
        float aimed = Mathf.Clamp(1.4f * Mathf.Lerp(config.passArrivalSoft, config.passArrivalHard, power) + 0.6f * reach, 10f, config.passMaxSpeed);
        return mode == 1 ? (aimed + free) / 2 : aimed;
    }

    bool crossLive;
    readonly bool[] aerialTried = new bool[2];

    // Centre : part exactement dans la direction du joueur, dosé par la jauge.
    void Cross(Footballer p, float power)
    {
        Vector3 dir = p.facing; dir.y = 0; dir.Normalize();
        Release(p);
        Ball.position = p.transform.position + dir * 1.2f + Vector3.down * 0.7f;
        Ball.linearVelocity = dir * Mathf.Lerp(config.crossMinSpeed, config.crossMaxSpeed, power)
            + Vector3.up * Mathf.Lerp(config.crossMinLift, config.crossMaxLift, power);
        crossLive = true; aerialTried[0] = aerialTried[1] = false;
    }

    // Le joueur le mieux placé de chaque équipe tente une reprise quand le centre redescend.
    PlayerCommand AutoAerial(Footballer p, PlayerCommand c)
    {
        if (Owner != null || Time.time - kickedAt > 3f) crossLive = false;
        if (!crossLive || p.keeper || p == lastKicker || aerialTried[p.team] || Time.time < p.defendReady) return c;
        if (Ball.position.y < 0.7f || Ball.position.y > 2.8f || Ball.linearVelocity.y > 0) return c;
        Vector3 d = Ball.position - p.transform.position; d.y = 0;
        if (d.magnitude > 1.8f) return c;
        aerialTried[p.team] = true;
        if (Random.value < config.aerialChance) c.shoot = true;
        return c;
    }

    // Tacle debout : coup de pied court, sans glissade.
    void StandTackle(Footballer p)
    {
        if (Time.time < p.tackleReady) return;
        p.tackleReady = Time.time + 0.7f;
        p.kickAt = Time.time;
        Vector3 d = Ball.position - p.transform.position; d.y = 0;
        float reach = config.standReach * (Owner != null && Owner.joga ? config.jogaProtect : 1f);
        if (Owner != null && Owner.team != p.team && !HandsOn && d.magnitude < reach && Time.time >= Owner.dodgeUntil)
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
        if (Mode(p) != 0 || !c.press || p.keeper) return c;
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
