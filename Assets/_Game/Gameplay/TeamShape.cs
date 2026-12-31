using System.Linq;
using UnityEngine;

// Placement collectif des joueurs sans ballon.
public static class TeamShape
{
    static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0, v.z);

    public static Vector3 Target(Footballer p, MatchManager m, Vector3 ball)
    {
        float dir = m.Dir(p.team), half = m.config.length / 2, width = m.config.width;
        float advance = ball.x * dir;
        var mates = m.players.Where(o => o.team == p.team && !o.keeper).ToList();
        int index = mates.IndexOf(p);
        float x, z;

        if (m.LastTeam == p.team)
        {
            // Ordre stable, porteur exclu : les deux premiers attaquent, les autres couvrent.
            var order = new[] { 0, 4, 2, 1, 3 }.Where(i => i < mates.Count && mates[i] != m.Owner).ToList();
            int rank = order.IndexOf(index);
            bool attacker = rank < 2;
            float side = rank % 2 == 0 ? 1 : -1;
            bool wide = Mathf.Abs(ball.z) > width * 0.25f;
            float ballSide = ball.z >= 0 ? 1 : -1;

            if (advance > half * 0.45f && wide)          // zone de centre : 1er et 2e poteau
            {
                if (attacker) { x = half - (rank == 0 ? 3.5f : 6f); z = rank == 0 ? ballSide * 2.5f : -ballSide * 3.5f; }
                else { x = half - 12f; z = side * 4f; }
            }
            else if (advance > half * 0.45f)             // axe : triangles de passe
            {
                x = attacker ? half - 6f : advance - 5f;
                z = side * (attacker ? 6f : 3f);
            }
            else
            {
                x = attacker ? Mathf.Min(advance + 9f, half - 5f) : advance - 6f;
                z = side * width * (attacker ? 0.3f : 0.18f);
            }
        }
        else
        {
            if (index == 2) return new Vector3(dir * half * 0.2f, 0, -ball.z * 0.4f);   // rampe de contre
            var rivals = m.players.Where(o => o.team != p.team && !o.keeper).ToList();
            var rival = Flat(rivals[index % rivals.Count].transform.position);
            if (rival.x * dir < 0)                       // marquage côté but, sans coller
                return rival + (new Vector3(-dir * half, 0, 0) - rival).normalized * 1.8f;
            x = Mathf.Min(advance - 6f, -5f);            // repli franc
            z = p.home.z * 0.7f;
        }
        return new Vector3(dir * Mathf.Clamp(x, -half + 2, half - 3), 0, Mathf.Clamp(z, -width / 2 + 1, width / 2 - 1));
    }
}
