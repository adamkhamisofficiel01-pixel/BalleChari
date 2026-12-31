using UnityEngine;

// Prise à la main, 5 secondes, et règle de la passe en retrait au pied.
public partial class MatchManager
{
    const float KeeperAreaDepth = 6f;

    public bool HandsOn { get; private set; }
    bool headTouch;
    public float HandsLeft => HandsOn && Owner != null ? Mathf.Max(0, config.handsTime - HeldTime) : -1f;

    bool CanUseHands(Footballer keeper) =>
        lastKicker == null || lastKicker == keeper || lastKicker.team != keeper.team || headTouch;

    void KeeperRules()
    {
        if (Owner == null || !Owner.keeper) { HandsOn = false; return; }
        if (!HandsOn) return;
        var p = Owner;
        // Ballon en main : rester près de son but.
        float line = -Dir(p.team) * config.length / 2;
        var pos = p.body.position;
        float edge = line + Dir(p.team) * KeeperAreaDepth;
        float x = Mathf.Clamp(pos.x, Mathf.Min(line, edge), Mathf.Max(line, edge));
        if (x != pos.x) { pos.x = x; p.body.position = p.transform.position = pos; }
        Ball.position = p.transform.position + p.facing * 0.55f + Vector3.up * 0.1f;
        if (HeldTime >= config.handsTime) { Kick(p, false, 0.9f); HandsOn = false; }   // dégagement automatique
    }
}