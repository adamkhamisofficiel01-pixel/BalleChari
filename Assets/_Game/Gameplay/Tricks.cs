using UnityEngine;

// Jonglage et levée de balle en cloche.
public partial class MatchManager
{
    bool Trick(Footballer p, PlayerCommand c)
    {
        if (Owner != p || p.keeper) { p.juggleUntil = 0; return false; }
        if (c.lift && Time.time >= p.skillReady)
        {
            p.skillReady = Time.time + config.skillCooldown;
            p.GetComponent<IPlayerVisual>()?.Trick(TrickKind.Lift);
            Vector3 dir = p.facing;
            Release(p);
            Ball.position = p.transform.position + dir * 0.9f + Vector3.down * 0.5f;
            Ball.linearVelocity = dir * config.liftForward + Vector3.up * config.liftHeight;
            style[p.team].Add(10);
            return true;
        }
        if (c.juggle && Time.time >= p.skillReady)
        {
            p.juggleUntil = Time.time + config.juggleTime;
            p.skillReady = p.juggleUntil + 0.3f;
            p.GetComponent<IPlayerVisual>()?.Trick(TrickKind.Juggle);
            style[p.team].Add(8);
        }
        return false;   // on peut continuer à courir, passer ou tirer en jonglant
    }

    Vector3 JuggleOffset(Footballer p) =>
        Time.time < p.juggleUntil ? Vector3.up * Mathf.Abs(Mathf.Sin(Time.time * 9f)) * 0.9f : Vector3.zero;
}
