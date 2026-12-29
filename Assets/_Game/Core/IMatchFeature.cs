// Point d'accroche : chaque nouveauté est un module indépendant.
public interface IMatchFeature
{
    string Status { get; }
    void MatchStarted();
    void Goal(int team);
    void Nutmeg(int team);
    void WallBounce();
    void Received(Footballer player, Footballer from);
    void Ended(int blue, int red);
    void Tick();
    void ResetState();
}

public abstract class MatchFeature : IMatchFeature
{
    public virtual string Status => null;
    public virtual void MatchStarted() { }
    public virtual void Goal(int team) { }
    public virtual void Nutmeg(int team) { }
    public virtual void WallBounce() { }
    public virtual void Received(Footballer player, Footballer from) { }
    public virtual void Ended(int blue, int red) { }
    public virtual void Tick() { }
    public virtual void ResetState() { }
}
