using UnityEngine;

// Roi du quartier : battre les 10 terrains, de plus en plus difficiles.
public class KingOfHood : MatchFeature
{
    readonly MatchManager m;
    public bool Active { get; private set; }
    string result;
    (bool two, bool ko, int goals, int arena, int difficulty) saved;
    public KingOfHood(MatchManager match) => m = match;

    public int Stage => PlayerPrefs.GetInt("roi");
    public override string Status => !Active ? null : result ?? $"Roi du quartier : étape {Stage + 1}/10";

    public void Start()
    {
        var s = m.setup;
        if (!Active) saved = (s.twoPlayers, s.knockout, s.goals, s.arena, m.config.difficulty);
        if (Stage >= 10) PlayerPrefs.SetInt("roi", 0);
        Active = true; result = null;
        s.twoPlayers = false; s.knockout = true; s.goals = 3; s.arena = Stage;
        m.config.difficulty = Stage < 3 ? 0 : Stage < 7 ? 1 : 2;
        m.StartMatch();
    }

    public override void Ended(int blue, int red)
    {
        if (!Active) return;
        if (blue <= red) { result = "Perdu... réessayez cette étape."; return; }
        PlayerPrefs.SetInt("roi", Stage + 1);
        result = Stage >= 10 ? "VOUS ÊTES LE ROI DU QUARTIER !" : "Quartier conquis !";
    }

    public override void ResetState()
    {
        if (!Active) return;
        Active = false;
        var s = m.setup;
        (s.twoPlayers, s.knockout, s.goals, s.arena, m.config.difficulty) = saved;
    }
}
