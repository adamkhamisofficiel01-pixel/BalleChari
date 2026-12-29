using UnityEngine;

// Une-deux avec le mur : +15 de style.
public class WallPass : MatchFeature
{
    readonly MatchManager m;
    public System.Action<int> success;
    float bounce = -9, shown;
    public WallPass(MatchManager match) => m = match;

    public override string Status => Time.time < shown ? "UNE-DEUX AVEC LE MUR !  +15" : null;
    public override void WallBounce() => bounce = Time.time;
    public override void Received(Footballer player, Footballer from)
    {
        if (from != null && from.team == player.team && Time.time - bounce < 2f)
        {
            m.style[player.team].Add(15);
            shown = Time.time + 2f;
            success?.Invoke(player.team);
        }
        bounce = -9;
    }
    public override void ResetState() { bounce = -9; shown = 0; }
}
