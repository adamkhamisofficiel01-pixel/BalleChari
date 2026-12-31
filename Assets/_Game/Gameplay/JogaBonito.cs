using System;
using UnityEngine;

// Passes stylées et finitions aériennes, sans touche supplémentaire.
public partial class MatchManager
{
    public event Action<Footballer> OnStylePass, OnAcrobaticShot, OnHeaderGoal;
    public string Popup { get; private set; }
    float popupUntil, curve;
    Footballer header;
    public bool ShowPopup => Time.unscaledTime < popupUntil;

    void Show(Footballer p, string text, int points)
    {
        Popup = text; popupUntil = Time.unscaledTime + 1.5f;
        style[p.team].Add(points);
    }

    // Appelé juste après le départ du ballon.
    void StyleKick(Footballer p, Vector3 dir, bool shoot, float power)
    {
        curve = 0; header = null;
        if (shoot) return;
        float dot = Vector3.Dot(p.facing, dir);
        if (dot > 0.35f) return;
        if (dot < -0.35f) Show(p, "TALONNADE !", 10);
        else
        {
            float side = Mathf.Sign(Vector3.SignedAngle(p.facing, dir, Vector3.up));
            float angle = p.joga ? 22f : 14f;
            Ball.linearVelocity = Quaternion.Euler(0, side * angle, 0) * Ball.linearVelocity;
            curve = -side * angle * 0.8f;   // degrés par seconde
            Show(p, "TRIVELA !", 10);
        }
        OnStylePass?.Invoke(p);
    }

    void BendBall()
    {
        if (curve == 0 || Ball.isKinematic) return;
        if (Owner != null || Time.time - kickedAt > 1.2f) { curve = 0; return; }
        Ball.linearVelocity = Quaternion.Euler(0, curve * Time.fixedDeltaTime, 0) * Ball.linearVelocity;
    }

    // Ballon en l'air + tir : tête, retourné ou reprise selon la hauteur et l'orientation.
    bool TryAerial(Footballer p, PlayerCommand cmd)
    {
        if (p.keeper || !cmd.shoot || Owner != null || Ball.position.y < 0.7f || Time.time < p.defendReady) return false;
        Vector3 toBall = Ball.position - p.transform.position; toBall.y = 0;
        if (toBall.magnitude > 1.8f) return false;

        Vector3 goal = new Vector3(Dir(p.team) * config.length / 2, 0, UnityEngine.Random.Range(-2.5f, 2.5f));
        Vector3 dir = goal - p.transform.position; dir.y = 0; dir.Normalize();
        float speed, lift = 0;
        p.acroUntil = Time.time + config.jumpTime; p.acroBack = false;
        if (Vector3.Dot(p.facing, dir) < -0.2f)
        {
            p.acroBack = true; speed = 24f; lift = 1f;
            Show(p, "RETOURNÉ !", 20); OnAcrobaticShot?.Invoke(p);
        }
        else if (Ball.position.y > 1.4f) { speed = 18f; lift = -1.5f; Show(p, "TÊTE !", 15); }
        else { speed = 23f; Show(p, "REPRISE DE VOLÉE !", 10); OnAcrobaticShot?.Invoke(p); }

        var kind = p.acroBack ? AerialKind.Bicycle : speed == 18f ? AerialKind.Header : AerialKind.Volley;
        p.GetComponent<IPlayerVisual>()?.Aerial(kind);
        crossLive = false;
        curve = 0; header = speed == 18f ? p : null;
        headTouch = speed == 18f; HandsOn = false;
        Ball.linearVelocity = dir * speed + Vector3.up * lift;
        lastKicker = p; kickedAt = p.kickAt = Time.time;
        p.defendReady = Time.time + config.defendCooldown;
        if (p == controlled) keyboard.Consume(); else if (p == controlled2) keyboard2.Consume();
        return true;
    }
}
