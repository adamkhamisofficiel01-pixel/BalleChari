using System.Collections.Generic;
using UnityEngine;

public static class TeamAI
{
    public static PlayerCommand Decide(Footballer p, MatchManager m)
    {
        var c = new PlayerCommand();
        var cfg = m.config;
        float dir = m.Dir(p.team);
        Vector3 goal = new Vector3(dir * cfg.length / 2, 0, 0);
        Vector3 ball = Flat(m.Ball.position);

        if (m.Owner == p)
        {
            float toGoal = Vector3.Distance(Flat(p.transform.position), goal);
            bool pressed = m.players.Exists(o => o.team != p.team && Vector3.Distance(o.transform.position, p.transform.position) < 3f);
            c.move = (goal - Flat(p.transform.position)).normalized;
            if (m.HeldTime < 0.4f) return c;
            if (m.style[p.team].Full && toGoal < 16f) c.special = true;
            if (pressed && Random.value < 0.03f) { if (Random.value < 0.5f) c.skill = true;  }
            if (!p.keeper && toGoal < cfg.length * 0.32f) { p.facing = (goal + Vector3.forward * Random.Range(-2.5f, 2.5f) - Flat(p.transform.position)).normalized; c.move = Vector3.zero; c.shoot = true; }
            else if ((p.keeper && m.HeldTime > 0.8f) || (!p.keeper && (pressed || m.HeldTime > 2.5f))) c.pass = true;
            return c;
        }

        var owner = m.Owner;
        if (!p.keeper && owner != null && owner.team != p.team && !owner.keeper &&
            Vector3.Distance(p.transform.position, owner.transform.position) < 2f && Random.value < cfg.aiTackle[p.team == 1 ? cfg.difficulty : 1])
        {
            p.facing = (Flat(owner.transform.position) - Flat(p.transform.position)).normalized;
            if (Vector3.Distance(p.transform.position, owner.transform.position) < 1.4f) if (Vector3.Distance(p.transform.position, owner.transform.position) < 1.4f) c.tackle = true; else c.slide = Random.value < 0.4f; else c.slide = Random.value < 0.4f;
        }

        // Contre et tête de l'IA.
        if (owner == null && m.Ball.position.y > 0.6f && Vector3.Distance(Flat(p.transform.position), ball) < 2f)
        {
            if (Vector3.Distance(ball, goal) < 12f) c.shoot = true; 
        }

        Vector3 target;
        if (p.keeper)
            target = new Vector3(p.home.x, 0, Mathf.Clamp(ball.z, -cfg.goalWidth / 2, cfg.goalWidth / 2));
        else if (m.Closest(p.team, ball) == p && (m.Owner == null || m.Owner.team != p.team) &&
                 (!Easy(p, m) || Vector3.Distance(Flat(p.transform.position), ball) < cfg.easyChaseRange))
        {
            // Un seul joueur par équipe dispute le ballon.
            target = ball;
            c.sprint = !Easy(p, m) && p.stamina > 0.25f;
        }
        else
        {
            target = TeamShape.Target(p, m, ball);
            // Pas de meute sur un ballon libre au sol.
            if (owner == null && m.Ball.position.y < 0.7f && m.LastTeam != p.team && Vector3.Distance(target, ball) < 4f)
                target = ball + (p.home - ball).normalized * 4f;
        }
        Vector3 d = target - Flat(p.transform.position);
        c.move = Vector3.ClampMagnitude(d, 1f);
        c.sprint |= !Easy(p, m) && d.magnitude > 6f && p.stamina > 0.4f;
        return c;
    }

    // IA adverse en Facile, contre un seul joueur humain.
    static bool Easy(Footballer p, MatchManager m) => !m.setup.twoPlayers && p.team == 1 && m.config.difficulty == 0;

    static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0, v.z);
}
