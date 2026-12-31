using UnityEngine;

public class HudView
{
    readonly MatchManager m;
    public HudView(MatchManager match) => m = match;

    public void Draw()
    {
        var title = Widgets.Title();
        var setup = m.setup; var score = m.Score;
        string a = m.catalog.jerseys[setup.jersey[0]].name, b = m.catalog.jerseys[setup.jersey[1]].name;
        int sec = Mathf.CeilToInt(Mathf.Max(0, m.TimeLeft));
        string clock = setup.knockout ? "K.O. à " + setup.goals : $"MT{m.Half}  {sec / 60}:{sec % 60:00}";
        GUI.Label(new Rect(0, 10, Screen.width, 40), $"{a} {score.Blue} - {score.Red} {b}  |  {clock}", title);
        GUI.Label(new Rect(0, Screen.height * 0.2f, Screen.width, 40), m.Paused ? "PAUSE" : m.Message, title);
        for (int t = 0; t < 2; t++)
        {
            float x = t == 0 ? 20 : Screen.width - 220;
            GUI.Box(new Rect(x, 55, 200, 24), "");
            GUI.color = m.catalog.jerseys[setup.jersey[t]].field;
            if (m.style[t].Value > 0) GUI.DrawTexture(new Rect(x + 2, 57, 1.96f * m.style[t].Value, 20), Texture2D.whiteTexture);
            GUI.color = Color.white;
            GUI.Label(new Rect(x, 82, 220, 24), m.style[t].Full ? (Mathf.Repeat(Time.unscaledTime, 0.8f) < 0.5f ? "POWER SHOT PRÊT !" : "") : m.catalog.captains[setup.captain[t]].name);
        }

        float line = Screen.height - 56;
        foreach (var feature in m.features)
            if (feature.Status != null) { GUI.Label(new Rect(20, line, 700, 24), feature.Status); line -= 22; }

        float cx = Screen.width / 2f, h = Screen.height * 0.2f + 45;
        if (m.Ended)
        {
            Footballer best = null; int goals = 0;
            foreach (var s in m.scorers) if (s.Value > goals) { best = s.Key; goals = s.Value; }
            string winner = score.Blue == score.Red ? "Match nul" : "Victoire : " + (score.Blue > score.Red ? a : b);
            string mvp = best == null ? "" : "Meilleur buteur : " +
                (best == m.captainPlayers[best.team] ? m.catalog.captains[setup.captain[best.team]].name : "un joueur " + (best.team == 0 ? a : b))
                + ", " + goals + " but(s)";
            GUI.Box(new Rect(cx - 230, h, 460, 60), winner + "\n" + mvp);
            if (m.focus.Button(h + 70, m.king.Active ? "Continuer le Roi du quartier" : "Rejouer")) { if (m.king.Active) m.king.Start(); else m.StartMatch(); }
            if (!m.king.Active && m.focus.Button(h + 114, "Changer les réglages")) m.ReturnToMenu(GameFlowState.Format);
            if (m.focus.Button(h + 158, "Menu principal")) m.ReturnToMenu(GameFlowState.Home);
        }
        for (int t = 0; t < 2; t++)   // énergie du joueur contrôlé
        {
            float stamina = m.Stamina(t);
            if (stamina < 0) continue;
            float x = t == 0 ? 20 : Screen.width - 220;
            GUI.color = stamina < 0.25f ? Color.red : Color.green;
            GUI.DrawTexture(new Rect(x, 108, 200 * stamina, 6), Texture2D.whiteTexture);
            GUI.color = Color.white;
        }
        if (m.ShowPopup && !m.Paused) GUI.Label(new Rect(0, Screen.height * 0.28f, Screen.width, 40), m.Popup, title);
        float charge = m.Charge;
        if (charge > 0 && !m.Paused)
        {
            Widgets.Veil(new Rect(cx - 104, Screen.height - 34, 208, 18));
            GUI.color = charge > 0.9f ? Color.red : Color.yellow;
            GUI.DrawTexture(new Rect(cx - 100, Screen.height - 30, 200 * charge, 10), Texture2D.whiteTexture);
            GUI.color = Color.white;
        }
        if (!m.Paused) return;
        Widgets.Veil(new Rect(cx - 200, h - 8, 400, 224));
        string[] levels = { "Facile", "Normal", "Difficile" };
        for (int i = 0; i < 3; i++)
            if (m.focus.Button(new Rect(cx - 180 + i * 125, h, 110, 34), (m.config.difficulty == i ? "> " : "") + levels[i]))
                m.config.difficulty = i;
        Widgets.QuickAudio(h + 46, m);
        if (m.focus.Button(h + 218, "Défense : " + (m.settings.defenseMode == 0 ? "Classique" : "Tactique")))
        { m.settings.defenseMode = 1 - m.settings.defenseMode; m.ApplySettings(); }
        if (m.focus.Button(h + 176, "Quitter le match")) m.ReturnToMenu(GameFlowState.Home);
    }
}
