using UnityEngine;

public enum ChallengeKind { Goals, Nutmegs, WallPasses }

// Un objectif par terrain pour l'équipe 1. Ajoutez ou modifiez ici.
public class Challenges : MatchFeature
{
    readonly (string text, ChallengeKind kind, int target)[] list =
    {
        ("Marquer 2 buts à Banala", ChallengeKind.Goals, 2), ("2 petits ponts devant le monument", ChallengeKind.Nutmegs, 2),
        ("2 une-deux avec le mur sur Tappi", ChallengeKind.WallPasses, 2), ("Marquer 3 buts à Rio", ChallengeKind.Goals, 3),
        ("3 petits ponts à Buenos Aires", ChallengeKind.Nutmegs, 3), ("2 une-deux à Miami", ChallengeKind.WallPasses, 2),
        ("Marquer 3 buts à New York", ChallengeKind.Goals, 3), ("3 petits ponts à Paris", ChallengeKind.Nutmegs, 3),
        ("3 une-deux à Tokyo", ChallengeKind.WallPasses, 3), ("Marquer 4 buts à Istanbul", ChallengeKind.Goals, 4),
    };
    readonly MatchManager m;
    int progress; bool active;
    public Challenges(MatchManager match) => m = match;

    public string Describe(int i) => list[i].text + (PlayerPrefs.GetInt("defi" + i) == 1 ? "  (réussi)" : "");
    public override string Status => !active ? null :
        $"Défi : {list[m.setup.arena].text}  {Mathf.Min(progress, list[m.setup.arena].target)}/{list[m.setup.arena].target}";

    public override void MatchStarted() { progress = 0; active = true; }
    public override void ResetState() { progress = 0; active = false; }
    public override void Goal(int team) => Count(ChallengeKind.Goals, team);
    public override void Nutmeg(int team) => Count(ChallengeKind.Nutmegs, team);
    public void Wall(int team) => Count(ChallengeKind.WallPasses, team);

    void Count(ChallengeKind kind, int team)
    {
        if (!active || team != 0 || list[m.setup.arena].kind != kind) return;
        if (++progress >= list[m.setup.arena].target) PlayerPrefs.SetInt("defi" + m.setup.arena, 1);
    }
}
