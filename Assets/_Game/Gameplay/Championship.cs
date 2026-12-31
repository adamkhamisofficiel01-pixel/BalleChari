using UnityEngine;

// Championnat : 5 journées contre les autres quartiers.
public class Championship : MatchFeature
{
    readonly MatchManager m;
    readonly string[] teams = { "Vous", "Bololo", "Banala", "Tappi", "Chari", "Mongo" };
    public bool Active { get; private set; }
    (bool two, bool ko, int minutes, int arena) saved;
    public Championship(MatchManager match) => m = match;

    public int Round => PlayerPrefs.GetInt("ligue_j");
    int Points(int i) => PlayerPrefs.GetInt("ligue_p" + i);
    void Add(int i, int points) => PlayerPrefs.SetInt("ligue_p" + i, Points(i) + points);
    public override string Status => Active ? $"Championnat : journée {Mathf.Min(Round + 1, 5)}/5" : null;

    public string Table()
    {
        var order = new int[teams.Length];
        for (int i = 0; i < order.Length; i++) order[i] = i;
        System.Array.Sort(order, (a, b) => Points(b) - Points(a));
        string text = "";
        for (int i = 0; i < order.Length; i++) text += $"{i + 1}. {teams[order[i]]}  -  {Points(order[i])} pts\n";
        return text;
    }

    public void Play()
    {
        if (Round >= 5) Restart();
        var s = m.setup;
        if (!Active) saved = (s.twoPlayers, s.knockout, s.minutes, s.arena);
        Active = true;
        s.twoPlayers = false; s.knockout = false; s.minutes = 4; s.arena = Round;
        m.StartMatch();
    }

    public void Restart()
    {
        PlayerPrefs.SetInt("ligue_j", 0);
        for (int i = 0; i < teams.Length; i++) PlayerPrefs.SetInt("ligue_p" + i, 0);
    }

    public override void Ended(int blue, int red)
    {
        if (!Active || Round >= 5) return;
        Add(0, blue > red ? 3 : blue == red ? 1 : 0);
        for (int i = 1; i < teams.Length; i++) Add(i, i == Round + 1 ? (red > blue ? 3 : red == blue ? 1 : 0) : new[] { 0, 1, 3 }[Random.Range(0, 3)]);
        PlayerPrefs.SetInt("ligue_j", Round + 1);
    }

    public override void ResetState()
    {
        if (!Active) return;
        Active = false;
        var s = m.setup;
        (s.twoPlayers, s.knockout, s.minutes, s.arena) = saved;
    }
}
