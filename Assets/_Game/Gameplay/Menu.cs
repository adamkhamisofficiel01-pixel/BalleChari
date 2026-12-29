using System.Collections.Generic;
using UnityEngine;

// Menus, affichage du match et résumé final.
public partial class MatchManager
{
    public readonly MatchSetup setup = new MatchSetup();
    readonly Catalog catalog = new Catalog();
    readonly Dictionary<Footballer, int> scorers = new Dictionary<Footballer, int>();
    bool preparing;
    readonly Footballer[] captainPlayers = new Footballer[2];
    readonly GameObject[] caps = new GameObject[2];

    // Appelé avant de construire le terrain.
    void ApplyChoices()
    {
        keyboard.shared = setup.twoPlayers;
        config.halfDuration = setup.minutes * 30f;
        foreach (var p in players)
        {
            var j = catalog.jerseys[setup.jersey[p.team]];
            p.GetComponent<Renderer>().material.color = p.keeper ? j.keeper : j.field;
            p.speedMul = p.shotMul = 1f;
        }
        for (int t = 0; t < 2; t++)
        {
            var captain = players.Find(p => p.team == t && !p.keeper);
            var card = catalog.captains[setup.captain[t]];
            captain.speedMul = card.speed; captain.shotMul = card.shot;
            captainPlayers[t] = captain;
            if (caps[t] != null) continue;
            var cap = Factory.Shape(PrimitiveType.Cylinder, "Brassard", captain.transform.position, new Vector3(1.05f, 0.08f, 1.05f), Color.yellow);
            Destroy(cap.GetComponent<Collider>());
            cap.transform.SetParent(captain.transform, true);
            cap.transform.localPosition = Vector3.up * 0.35f;
            caps[t] = cap;
        }
        var mat = Ball.GetComponent<Renderer>().material;
        mat.mainTexture = Resources.Load<Texture2D>("Balls/" + setup.ball);
    }

    bool Cycle(float y, string label, string value, out int step)
    {
        float x = 20;
        GUI.Box(new Rect(x, y, 520, 30), "");
        GUI.Label(new Rect(x + 10, y + 5, 150, 24), label);
        GUI.Label(new Rect(x + 210, y + 5, 230, 24), value);
        step = GUI.Button(new Rect(x + 165, y + 3, 36, 24), "<") ? -1 : 0;
        if (GUI.Button(new Rect(x + 475, y + 3, 36, 24), ">")) step = 1;
        return step != 0;
    }

    static int Wrap(int v, int n) => (v + n) % n;

    void DrawMenu(GUIStyle title)
    {
        float w = Screen.width / 2f;
        GUI.Label(new Rect(0, 10, Screen.width, 40), "BALLE CHARI", title);
        if (!preparing)
        {
            GUI.Box(new Rect(w - 150, 72, 300, 186), "");
            if (GUI.Button(new Rect(w - 120, 90, 240, 44), "Solo contre l'IA")) { setup.twoPlayers = false; preparing = true; }
            if (GUI.Button(new Rect(w - 120, 144, 240, 44), "2 joueurs")) { setup.twoPlayers = true; preparing = true; }
            if (GUI.Button(new Rect(w - 120, 198, 240, 44), "Quitter le jeu")) Application.Quit();
            return;
        }
        float y = 52; int d; bool changed = false;
        GUI.Box(new Rect(10, 46, 540, 370), "");
        if (Cycle(y, "Mode", setup.knockout ? "K.O. : premier à N buts" : "Match au temps", out d)) setup.knockout = !setup.knockout;
        if (setup.knockout) { if (Cycle(y += 33, "Buts pour gagner", setup.goals.ToString(), out d)) setup.goals = Wrap(setup.goals - 1 + d, 10) + 1; }
        else if (Cycle(y += 33, "Durée", setup.minutes + " minutes", out d)) setup.minutes = Wrap(setup.minutes / 2 - 1 + d, 5) * 2 + 2;
        for (int t = 0; t < 2; t++)
        {
            if (Cycle(y += 33, "Maillot équipe " + (t + 1), catalog.jerseys[setup.jersey[t]].name, out d))
            {
                setup.jersey[t] = Wrap(setup.jersey[t] + d, catalog.jerseys.Length);
                if (setup.jersey[t] == setup.jersey[1 - t]) setup.jersey[t] = Wrap(setup.jersey[t] + d, catalog.jerseys.Length);
                changed = true;
            }
            if (Cycle(y += 33, "Capitaine " + (t + 1), catalog.captains[setup.captain[t]].name, out d))
                setup.captain[t] = Wrap(setup.captain[t] + d, catalog.captains.Length);
        }
        if (Cycle(y += 33, "Ballon", catalog.balls[setup.ball], out d)) { setup.ball = Wrap(setup.ball + d, catalog.balls.Length); changed = true; }
        if (Cycle(y += 33, "Terrain", arenas[setup.arena], out d)) { setup.arena = Wrap(setup.arena + d, arenas.Length); changed = true; }

        string[] names = { "Musique", "Ambiance", "Commentaire" };
        float[] volumes = { sound.music, sound.effects, sound.voice };
        for (int i = 0; i < 3; i++)
        {
            GUI.Label(new Rect(20 + i * 180, y + 32, 90, 22), names[i]);
            volumes[i] = GUI.HorizontalSlider(new Rect(105 + i * 180, y + 38, 80, 20), volumes[i], 0, 1);
        }
        sound.music = volumes[0]; sound.effects = volumes[1]; sound.voice = volumes[2];

        float pw = Mathf.Min(400, Screen.width - 570);
        if (pw > 120) GUI.DrawTexture(new Rect(560, 80, pw, pw / 2), previewCam.targetTexture);

        if (GUI.Button(new Rect(20, y += 60, 150, 36), "Retour")) preparing = false;
        if (GUI.Button(new Rect(180, y, 360, 36), "JOUER")) { LoadArena(setup.arena); NewMatch(); sound.Match(setup.arena); }
        else if (changed) LoadArena(setup.arena);   // le stade choisi s'affiche derrière le menu
    }

    void OnGUI()
    {
        bool released = Event.current.type == EventType.MouseUp;
        GUI.changed = false;
        DrawScreen();
        if (released && GUI.changed) sound.Click();   // clic sur un bouton
    }

    void DrawScreen()
    {
        var title = new GUIStyle(GUI.skin.label) { fontSize = 28, alignment = TextAnchor.MiddleCenter };
        if (state == State.Menu) { DrawMenu(title); return; }

        string a = catalog.jerseys[setup.jersey[0]].name, b = catalog.jerseys[setup.jersey[1]].name;
        int sec = Mathf.CeilToInt(Mathf.Max(0, timeLeft));
        string clock = setup.knockout ? "K.O. à " + setup.goals : $"MT{half}  {sec / 60}:{sec % 60:00}";
        GUI.Label(new Rect(0, 10, Screen.width, 40), $"{a} {score.Blue} - {score.Red} {b}  |  {clock}", title);
        GUI.Label(new Rect(0, Screen.height * 0.25f, Screen.width, 40), paused ? "PAUSE (Échap)" : message, title);
        for (int t = 0; t < 2; t++)
        {
            float x = t == 0 ? 20 : Screen.width - 220;
            GUI.Box(new Rect(x, 55, 200, 24), "");
            GUI.color = catalog.jerseys[setup.jersey[t]].field;
            if (style[t].Value > 0) GUI.DrawTexture(new Rect(x + 2, 57, 1.96f * style[t].Value, 20), Texture2D.whiteTexture);
            GUI.color = Color.white;
            GUI.Label(new Rect(x, 82, 220, 24), style[t].Full ? "TIR SPÉCIAL PRÊT !" : catalog.captains[setup.captain[t]].name);
        }

        float cx = Screen.width / 2f, h = Screen.height * 0.25f + 45;
        if (state == State.End)
        {
            string winner = score.Blue == score.Red ? "Match nul" : "Victoire : " + (score.Blue > score.Red ? a : b);
            Footballer best = null; int goals = 0;
            foreach (var s in scorers) if (s.Value > goals) { best = s.Key; goals = s.Value; }
            string mvp = best == null ? "" : "Meilleur buteur : " +
                (best == captainPlayers[best.team] ? catalog.captains[setup.captain[best.team]].name : "joueur " + (players.IndexOf(best) % 6))
                + " (" + (best.team == 0 ? a : b) + "), " + goals + " but(s)";
            GUI.Box(new Rect(cx - 230, h, 460, 70), winner + "\n" + mvp);
            if (GUI.Button(new Rect(cx - 210, h + 80, 200, 40), "Rejouer")) NewMatch();
            if (GUI.Button(new Rect(cx + 10, h + 80, 200, 40), "Changer les réglages")) { preparing = true; state = State.Menu; sound.Menu(); }
        }
        if (!paused) return;
        string[] levels = { "Facile", "Normal", "Difficile" };
        for (int i = 0; i < 3; i++)
            if (GUI.Button(new Rect(cx - 180 + i * 125, h, 110, 40), (config.difficulty == i ? "> " : "") + levels[i]))
                config.difficulty = i;
        if (GUI.Button(new Rect(cx - 100, h + 55, 200, 40), "Quitter le match"))
        {
            paused = false; Time.timeScale = 1;
            preparing = false; state = State.Menu; sound.Menu();
        }
    }
}
