using UnityEngine;

public class MenuView
{
    readonly MatchManager m;
    public MenuView(MatchManager match) => m = match;
    int challenge;

    void Next(GameFlowState s) => m.router.Go(s);

    public void Draw()
    {
        var setup = m.setup; var screen = m.router.Current; float y = 70; int d;
        Widgets.Veil(new Rect(Screen.width / 2f - 280, 5, 560, Screen.height - 10));
        GUI.Label(new Rect(0, 12, Screen.width, 40), "BALLE CHARI", Widgets.Title());
        switch (screen)
        {
            case GameFlowState.Home:
                if (Widgets.Button(y, "Jouer")) Next(GameFlowState.Play);
                if (Widgets.Button(y += 46, "Menu")) Next(GameFlowState.Hub);
                if (Widgets.Button(y += 46, "Settings")) Next(GameFlowState.Settings);
                if (Widgets.Button(y += 46, "Main Settings")) Next(GameFlowState.MainSettings);
                if (Widgets.Button(y += 46, "Quitter le jeu")) Application.Quit();
                return;
            case GameFlowState.Play:
                if (Widgets.Button(y, "vs IA")) { setup.twoPlayers = false; Next(GameFlowState.Format); }
                if (Widgets.Button(y += 46, "1v1 Local (2 joueurs)")) { setup.twoPlayers = true; Next(GameFlowState.Format); }
                break;
            case GameFlowState.Format:
                if (Widgets.Cycle(y, "Format", setup.knockout ? "K.O." : "Match complet") != 0) setup.knockout = !setup.knockout;
                d = Widgets.Cycle(y += 34, setup.knockout ? "Buts" : "Durée", setup.knockout ? setup.goals.ToString() : setup.minutes + " minutes");
                if (d != 0 && setup.knockout) setup.goals = Widgets.Wrap(setup.goals - 1 + d, 10) + 1;
                else if (d != 0) setup.minutes = Widgets.Wrap(setup.minutes / 2 - 1 + d, 5) * 2 + 2;
                if (Widgets.Button(y += 46, "Suivant : stade")) { m.ShowArena(); Next(GameFlowState.Stadium); }
                break;
            case GameFlowState.Stadium:
                d = Widgets.Cycle(y, "Stade", m.Arenas[setup.arena]);
                if (d != 0) { setup.arena = Widgets.Wrap(setup.arena + d, m.Arenas.Length); m.ShowArena(); }
                if (Widgets.Button(y += 46, "Suivant : ballon")) Next(GameFlowState.BallChoice);
                break;
            case GameFlowState.BallChoice:
                d = Widgets.Cycle(y, "Ballon", m.catalog.balls[setup.ball]);
                if (d != 0) { setup.ball = Widgets.Wrap(setup.ball + d, m.catalog.balls.Length); m.ShowArena(); }
                GUI.DrawTextureWithTexCoords(new Rect(Screen.width / 2f - 80, y += 40, 160, 200), m.PreviewTexture, new Rect(0.3f, 0, 0.4f, 1));
                if (Widgets.Button(y += 210, "Suivant : maillots")) Next(GameFlowState.Jerseys);
                break;
            case GameFlowState.Jerseys:
                for (int t = 0; t < 2; t++)
                {
                    d = Widgets.Cycle(y, "Maillot équipe " + (t + 1), m.catalog.jerseys[setup.jersey[t]].name);
                    if (d != 0)
                    {
                        int n = m.catalog.jerseys.Length;
                        setup.jersey[t] = Widgets.Wrap(setup.jersey[t] + d, n);
                        if (setup.jersey[t] == setup.jersey[1 - t]) setup.jersey[t] = Widgets.Wrap(setup.jersey[t] + d, n);
                        m.ShowArena();
                    }
                    d = Widgets.Cycle(y += 34, "Capitaine " + (t + 1), m.catalog.captains[setup.captain[t]].name);
                    if (d != 0) setup.captain[t] = Widgets.Wrap(setup.captain[t] + d, m.catalog.captains.Length);
                    y += 34;
                }
                GUI.DrawTexture(new Rect(Screen.width / 2f - 130, y, 260, 130), m.PreviewTexture);
                if (Widgets.Button(y += 135, "COUP D'ENVOI")) m.StartMatch();
                break;
            case GameFlowState.Hub:
                GUI.DrawTexture(new Rect(Screen.width / 2f - 160, y, 320, 160), m.PreviewTexture);
                d = Widgets.Cycle(y += 170, "Défi de quartier", m.challenges.Describe(challenge));
                challenge = Widgets.Wrap(challenge + d, m.Arenas.Length);
                if (Widgets.Button(y += 40, "Jouer ce défi"))
                {
                    setup.arena = challenge; setup.knockout = false; setup.twoPlayers = false;
                    m.StartMatch();
                }
                if (Widgets.Button(y += 44, $"Roi du quartier : étape {Mathf.Min(m.king.Stage + 1, 10)}/10")) m.king.Start();
                break;
            case GameFlowState.Settings:
                Widgets.QuickAudio(y, m);
                y += 130;
                break;
            case GameFlowState.MainSettings:
                MainSettings(ref y);
                break;
        }
        if (Widgets.Button(y + 46, "Retour")) m.router.Back();
    }

    void MainSettings(ref float y)
    {
        var s = m.settings;
        string[] cameras = { "Street PSP", "Large 2J", "Haute" };
        int d = Widgets.Cycle(y, "Caméra", cameras[s.camera % 3]);
        if (d != 0) s.camera = Widgets.Wrap(s.camera + d, 3);
        int f = Widgets.Cycle(y += 34, "Champ de vision", (52 + s.fov).ToString());
        s.fov = Mathf.Clamp(s.fov + f * 4, -12, 16);
        int a = Widgets.Cycle(y += 34, "Anticipation", s.lookAhead.ToString("0.00"));
        s.lookAhead = Mathf.Clamp(s.lookAhead + a * 0.05f, 0, 0.5f);
        int r = Widgets.Cycle(y += 34, "Ralentis de but", s.slowMotion ? "Activés" : "Désactivés");
        if (r != 0) s.slowMotion = !s.slowMotion;
        if (Widgets.Cycle(y += 34, "Plein écran", Screen.fullScreen ? "Oui" : "Non") != 0) Screen.fullScreen = !Screen.fullScreen;
        int q = Widgets.Cycle(y += 34, "Graphismes", QualitySettings.names[QualitySettings.GetQualityLevel()]);
        if (q != 0) QualitySettings.SetQualityLevel(Widgets.Wrap(QualitySettings.GetQualityLevel() + q, QualitySettings.names.Length), true);
        if (d != 0 || f != 0 || a != 0 || r != 0) m.ApplySettings();
        float x = Screen.width / 2f - 260;
        var names = PadReader.Devices().ConvertAll(p => p.displayName);
        GUI.Label(new Rect(x, y += 34, 540, 44), $"Manettes détectées : {names.Count}  {string.Join(", ", names)}\nBouton enfoncé : {PadReader.Held()}");
        y += 8;
    }
}
