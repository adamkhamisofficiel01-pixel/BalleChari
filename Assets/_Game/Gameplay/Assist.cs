using UnityEngine;

// Assistances IA pour les joueurs humains, activables une par une.
public partial class MatchManager
{
    PlayerCommand Assist(Footballer p, PlayerCommand c)
    {
        if (p.keeper) return c;
        Vector3 me = p.transform.position, ball = Ball.position; me.y = ball.y = 0;
        bool theirs = Owner != null && Owner.team != p.team;

        if (settings.defenseMode == 1) return c;   // Tactique : contrôle manuel complet
        // Défense : sans ordre du joueur, se placer entre le porteur et son but.
        if (settings.assistDefense && theirs && c.move.sqrMagnitude < 0.04f)
        {
            var goal = new Vector3(-Dir(p.team) * config.length / 2, 0, 0);
            var spot = ball + (goal - ball).normalized * 1.8f;
            c.move = Vector3.ClampMagnitude(spot - me, 1f);
        }
        // Récupération : attirer la course vers un ballon proche.
        if (settings.assistRecover && (theirs || Owner == null) && Vector3.Distance(me, ball) < 4f)
            c.move = Vector3.ClampMagnitude(c.move + (ball - me).normalized * 0.6f, 1f);
        return c;
    }

    Vector3 AssistShot(Footballer p, Vector3 dir)
    {
        var goal = new Vector3(Dir(p.team) * config.length / 2, p.transform.position.y, 0) - p.transform.position;
        return Vector3.Dot(dir, goal.normalized) > 0.2f ? Vector3.Slerp(dir, goal.normalized, 0.7f) : dir;
    }
}
