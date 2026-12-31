using UnityEngine;
using UnityEngine.InputSystem;

// Power Shot : élan, annulation si le ballon est perdu, zoom et signal "jauge pleine".
public partial class MatchManager
{
    Footballer charging;
    float fireAt, punchAt = -9f, rumbleUntil;
    Gamepad rumbling;
    readonly bool[] wasFull = new bool[2];
    Transform hint;

    public int LastTeam => Owner != null ? Owner.team : lastKicker != null ? lastKicker.team : -1;

    // Zoom bref (0,1 s aller, 0,1 s retour), jamais en pause ni en replay.
    public float Punch
    {
        get
        {
            float t = Time.unscaledTime - punchAt;
            if (paused || Replaying || settings.reduceShake || t < 0 || t > 0.2f) return 0;
            return Mathf.Sin(t / 0.2f * Mathf.PI);
        }
    }

    void StartPowerShot(Footballer p)
    {
        charging = p; fireAt = Time.time + config.powerWindup;
        p.GetComponent<IPlayerVisual>()?.PowerShot(config.powerWindup);
    }

    // Renvoie true tant que le joueur prend son élan.
    bool Winding(Footballer p, PlayerCommand c)
    {
        if (charging != p) return false;
        if (Owner != p) { charging = null; return false; }   // ballon perdu : la jauge reste pleine
        p.Move(c.move, config.playerSpeed * 0.25f);
        if (Time.time < fireAt) return true;
        charging = null;
        style[p.team].Reset();
        Kick(p, true);
        Ball.linearVelocity = Ball.linearVelocity.normalized * config.specialSpeed;
        specialUntil = Time.time + 1f;
        punchAt = Time.unscaledTime;
        return true;
    }

    // Vibration courte quand la jauge d'un joueur humain devient pleine.
    void PowerSignal()
    {
        if (charging != null && Owner != charging) charging = null;   // ballon perdu : élan annulé
        for (int t = 0; t < 2; t++)
        {
            bool full = style[t].Full, human = t == 0 || setup.twoPlayers;
            if (full && !wasFull[t] && human && state == State.Playing && PadReader.Get(t, settings.device) is Gamepad g)
            {
                g.SetMotorSpeeds(0.25f, 0.45f);
                rumbling = g; rumbleUntil = Time.unscaledTime + 0.2f;
            }
            wasFull[t] = full;
        }
        if (rumbling != null && (paused || state != State.Playing || Time.unscaledTime > rumbleUntil))
        {
            rumbling.ResetHaptics();
            rumbling = null;
        }
    }

    // Anneau discret sous la meilleure cible de passe du porteur humain.
    void PassHint()
    {
        if (hint == null)
        {
            var go = Factory.Shape(PrimitiveType.Cylinder, "CiblePasse", Vector3.down * 9, new Vector3(1.3f, 0.015f, 1.3f), Color.white);
            Destroy(go.GetComponent<Collider>());
            go.GetComponent<Renderer>().material.shader = Shader.Find("Sprites/Default");
            hint = go.transform;
        }
        bool show = state == State.Playing && Owner != null && (Owner == controlled || Owner == controlled2)
            && Owner.transform.position.x * Dir(Owner.team) > 0;
        var mate = show ? BestMate(Owner) : null;
        if (mate == null) { hint.position = Vector3.down * 9; return; }
        hint.position = mate.transform.position + Vector3.down * 0.96f;
        var color = marker.GetComponent<Renderer>().material.color;
        color.a *= 0.45f;
        hint.GetComponent<Renderer>().material.color = color;
    }

    // Coéquipier le mieux placé dans la direction du regard, hors lignes coupées.
    Footballer BestMate(Footballer p)
    {
        Footballer chosen = null;
        float best = float.MinValue, forward = Dir(p.team);
        foreach (var mate in players)
        {
            if (mate.team != p.team || mate == p || mate.keeper) continue;
            Vector3 to = mate.transform.position - p.transform.position;
            float s = Vector3.Dot(to.normalized, p.facing) * 10 + to.x * forward * 0.3f - to.magnitude * 0.2f;
            foreach (var o in players)
            {
                if (o.team == p.team) continue;
                Vector3 rel = o.transform.position - p.transform.position;
                float k = Mathf.Clamp01(Vector3.Dot(rel, to) / to.sqrMagnitude);
                if ((rel - to * k).magnitude < 1.2f) s -= 6f;
            }
            if (s > best) { best = s; chosen = mate; }
        }
        return chosen;
    }
}
