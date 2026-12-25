using System.Collections.Generic;
using UnityEngine;

public static class TeamAI
{
    public static PlayerCommand Decide(Footballer p, MatchManager m)
    {
        var c = new PlayerCommand();
        var cfg = m.config;
        float dir = p.team == 0 ? 1 : -1;
        Vector3 goal = new Vector3(dir * cfg.length / 2, 0, 0);
        Vector3 ball = Flat(m.Ball.position);

        if (m.Owner == p)
        {
            float toGoal = Vector3.Distance(Flat(p.transform.position), goal);
            bool pressed = m.players.Exists(o => o.team != p.team && Vector3.Distance(o.transform.position, p.transform.position) < 3f);
            c.move = (goal - Flat(p.transform.position)).normalized;
            if (m.HeldTime < 0.4f) return c;
            if (!p.keeper && toGoal < 12f) { p.facing = (goal + Vector3.forward * Random.Range(-2.5f, 2.5f) - Flat(p.transform.position)).normalized; c.move = Vector3.zero; c.shoot = true; }
            else if (p.keeper || pressed || m.HeldTime > 2.5f) c.pass = true;
            return c;
        }

        Vector3 target;
        if (p.keeper)
            target = new Vector3(p.home.x, 0, Mathf.Clamp(ball.z, -cfg.goalWidth / 2, cfg.goalWidth / 2));
        else if (m.Closest(p.team, ball) == p && (m.Owner == null || m.Owner.team != p.team))
            target = ball;
        else
            target = p.home + new Vector3(ball.x * 0.6f, 0, ball.z * 0.25f);

        Vector3 d = target - Flat(p.transform.position);
        c.move = Vector3.ClampMagnitude(d, 1f);
        return c;
    }

    static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0, v.z);
}
