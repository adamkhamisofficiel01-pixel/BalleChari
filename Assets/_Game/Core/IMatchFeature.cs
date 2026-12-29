// Point d'accroche V6.3 : mur, défis, chèvres, harmattan, Roi du quartier.
public interface IMatchFeature
{
    void MatchStarted();
    void Goal(int team);
    void Nutmeg(int team);
    void WallBounce();
    void Tick();
    void ResetState();
}

public abstract class MatchFeature : IMatchFeature
{
    public virtual void MatchStarted() { }
    public virtual void Goal(int team) { }
    public virtual void Nutmeg(int team) { }
    public virtual void WallBounce() { }
    public virtual void Tick() { }
    public virtual void ResetState() { }
}
