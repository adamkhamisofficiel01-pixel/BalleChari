using UnityEngine;

// Les gestes "street". Ajoutez ici les prochains dribbles.
public partial class MatchManager
{
    public readonly StyleMeter[] style = { new StyleMeter(), new StyleMeter() };
    float specialUntil;

    // Renvoie true si un geste a été exécuté.
    bool TrySkill(Footballer p, PlayerCommand cmd)
    {
        if (Owner != p || p.keeper) return false;

        if (cmd.special && style[p.team].Full)
        {
            style[p.team].Reset();
            Kick(p, true);
            Ball.linearVelocity = Ball.linearVelocity.normalized * config.specialSpeed;
            specialUntil = Time.time + 1f;
            return true;
        }
        if (Time.time < p.skillReady) return false;

        if (cmd.nutmeg)
        {
            var rival = players.Find(o => o.team != p.team && !o.keeper &&
                Vector3.Distance(o.transform.position, p.transform.position) < 2.5f &&
                Vector3.Dot((o.transform.position - p.transform.position).normalized, p.facing) > 0.7f);
            if (rival == null) return false;
            Vector3 dir = rival.transform.position - p.transform.position; dir.y = 0; dir.Normalize();
            Release(p);
            Ball.position = Inside(rival.transform.position + dir * 1.3f) + Vector3.up * 0.3f;
            Ball.linearVelocity = dir * 5f;
            rival.stunUntil = Time.time + 0.6f;
            Dodge(p);
            style[p.team].Add(25);
            sound.Say("petit_pont");
            features.ForEach(x => x.Nutmeg(p.team));
            return true;
        }
        if (cmd.skill)
        {
            Dodge(p);
            style[p.team].Add(5);
            return true;
        }
        return false;
    }

    void Dodge(Footballer p)
    {
        p.dodgeUntil = Time.time + config.dribbleTime;
        p.skillReady = Time.time + config.skillCooldown * (p.joga ? config.jogaCooldown : 1f);
    }

    Vector3 Inside(Vector3 v) => new Vector3(
        Mathf.Clamp(v.x, -config.length / 2 + 0.5f, config.length / 2 - 0.5f), 0,
        Mathf.Clamp(v.z, -config.width / 2 + 0.5f, config.width / 2 - 0.5f));
}
