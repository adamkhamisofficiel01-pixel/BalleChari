using UnityEngine;

public class HudView
{
    readonly MatchManager m;
    public HudView(MatchManager match) => m = match;

    public void Draw()
    {
        var title = Widgets.Title();
        var setup = m.setup; var score = m.Score;
        float cx = Screen.width / 2f, h = Screen.height * 0.2f + 45;
        if (m.Paused) { Pause(title, h); return; }

        string a = m.catalog.jerseys[setup.jersey[0]].name, b = m.catalog.jerseys[setup.jersey[1]].name;
        int sec = Mathf.CeilToInt(Mathf.Max(0, m.TimeLeft));
        string clock = setup.knockout ? "K.O. à " + setup.goals : $"MT{m.Half}  {sec / 60}:{sec % 60:00}";
        GUI.Label(new Rect(0, 10, Screen.width, 40), $"{a} {score.Blue} - {score.Red} {b}  |  {clock}", title);
        GUI.Label(new Rect(0, Screen.height * 0.2f, Screen.width, 40), m.Message, title);
        for (int t = 0; t < 2; t++)
        {
            float x = t == 0 ? 20 : Screen.width - 220;
            GUI.Box(new Rect(x, 55, 200, 24), "");
            GUI.color = m.catalog.jerseys[setup.jersey[t]].field;
            if (m.style[t].Value > 0) GUI.DrawTexture(new Rect(x + 2, 57, 1.96f * m.style[t].Value, 20), Texture2D.whiteTexture);
            GUI.color = Color.white;
            GUI.Label(new Rect(x, 82, 220, 24), m.style[t].Full ? "POWER SHOT PRÊT !" : m.catalog.captains[setup.captain[t]].name);
            float stamina = m.Stamina(t);
            if (stamina < 0) continue;
            GUI.color = stamina < 0.25f ? Color.red : Color.green;
            GUI.DrawTexture(new Rect(x, 108, 200 * stamina, 6), Texture2D.whiteTexture);
            GUI.color = Color.white;
        }
        if (m.HandsLeft >= 0) GUI.Label(new Rect(0, 48, Screen.width, 40), $"Gardien : {Mathf.CeilToInt(m.HandsLeft)} s", title);
        if (m.ShowPopup) GUI.Label(new Rect(0, Screen.height * 0.28f, Screen.width, 40), m.Popup, title);
        if (m.Charge > 0)
        {
            Widgets.Veil(new Rect(cx - 104, Screen.height - 34, 208, 18));
            GUI.color = m.Charge > 0.9f ? Color.red : Color.yellow;
            GUI.DrawTexture(new Rect(cx - 100, Screen.height - 30, 200 * m.Charge, 10), Texture2D.whiteTexture);
            GUI.color = Color.white;
        }
        float line = Screen.height - 56;
        foreach (var feature in m.features)
            if (feature.Status != null) { GUI.Label(new Rect(20, line, 700, 24), feature.Status); line -= 22; }
        if (m.Ended) End(h, a, b);
    }

    // Pause : caméra, zoom et aperçu seulement.
    void Pause(GUIStyle title, float h)
    {
        var s = m.settings;
        Widgets.Veil(new Rect(Screen.width / 2f - 280, h - 50, 560, 260));
        GUI.Label(new Rect(0, h - 45, Screen.width, 36), "PAUSE", title);
        string[] cameras = { "Street PSP", "Large 2J", "Haute" };
        int d = m.focus.Cycle(h, "Caméra", cameras[m.cameraView % 3]);
        if (d != 0) { s.camera = Widgets.Wrap(m.cameraView + d, 3); m.ApplySettings(); }
        int z = m.focus.Cycle(h + 34, "Zoom", (52 + s.fov).ToString());
        if (z != 0) { s.fov = Mathf.Clamp(s.fov + z * 4, -12, 16); m.ApplySettings(); }
        if (m.focus.Cycle(h + 68, "Aperçu du terrain", m.Overview ? "Vue d'ensemble" : "Jeu") != 0) m.Overview = !m.Overview;
        if (m.focus.Button(h + 112, "Reprendre")) m.Resume();
        if (m.focus.Button(h + 156, "Quitter le match")) m.ReturnToMenu(GameFlowState.Home);
    }

    void End(float h, string a, string b)
    {
        var score = m.Score;
        Footballer best = null; int goals = 0;
        foreach (var s in m.scorers) if (s.Value > goals) { best = s.Key; goals = s.Value; }
        string winner = score.Blue == score.Red ? "Match nul" : "Victoire : " + (score.Blue > score.Red ? a : b);
        string mvp = best == null ? "" : "Meilleur buteur : " +
            (best == m.captainPlayers[best.team] ? m.catalog.captains[m.setup.captain[best.team]].name : "un joueur " + (best.team == 0 ? a : b))
            + ", " + goals + " but(s)";
        GUI.Box(new Rect(Screen.width / 2f - 230, h, 460, 60), winner + "\n" + mvp);
        bool story = m.king.Active || m.league.Active;
        if (m.focus.Button(h + 70, story ? "Continuer" : "Rejouer"))
        {
            if (m.king.Active) m.king.Start();
            else if (m.league.Active) { if (m.league.Round < 5) m.league.Play(); else m.ReturnToMenu(GameFlowState.League); }
            else m.StartMatch();
        }
        if (!story && m.focus.Button(h + 114, "Changer les réglages")) m.ReturnToMenu(GameFlowState.Format);
        if (m.focus.Button(h + 158, "Accueil")) m.ReturnToMenu(GameFlowState.Home);
    }
}
