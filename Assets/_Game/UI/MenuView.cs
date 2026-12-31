using UnityEngine;

public class MenuView
{
    readonly MatchManager m;
    readonly Texture2D[] backgrounds = Resources.LoadAll<Texture2D>("Backgrounds");
    int background;
    bool wasElsewhere = true;
    readonly PadView pad;
    bool buttonsPage;
    public MenuView(MatchManager match) { m = match; pad = new PadView(match); }
    int challenge;

    void Next(GameFlowState s) => m.router.Go(s);

    public void Draw()
    {
        var setup = m.setup; var screen = m.router.Current; float y = 70; int d;
        // Fond tiré au sort à chaque retour à l'accueil.
        bool home = screen == GameFlowState.Home || screen == GameFlowState.Match;
        if (home && wasElsewhere && backgrounds.Length > 0) background = Random.Range(0, backgrounds.Length);
        wasElsewhere = !home;
        if (home && backgrounds.Length > 0)
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), backgrounds[background], ScaleMode.ScaleAndCrop);
        Widgets.Veil(new Rect(Screen.width / 2f - 280, 5, 560, Screen.height - 10));
        GUI.Label(new Rect(0, 12, Screen.width, 40), "BALLE CHARI", Widgets.Title());
        switch (screen)
        {
            case GameFlowState.Home:
                if (m.focus.Button(y, "Match")) Next(GameFlowState.Match);
                if (m.focus.Button(y += 46, "Réglages")) Next(GameFlowState.MainSettings);
                if (m.focus.Button(y += 46, "Quitter le jeu")) Application.Quit();
                return;
            case GameFlowState.Match:
                if (m.focus.Button(y, "Match amical")) Next(GameFlowState.Friendly);
                if (m.focus.Button(y += 46, "Mode quartier")) { setup.arena = 0; m.ShowArena(); Next(GameFlowState.Quarter); }
                break;
            case GameFlowState.Friendly:
                if (m.focus.Button(y, "Match simple")) Next(GameFlowState.Simple);
                if (m.focus.Button(y += 46, "Championnat")) Next(GameFlowState.League);
                break;
            case GameFlowState.Simple:
                if (m.focus.Button(y, "Contre l'IA")) { setup.twoPlayers = false; Next(GameFlowState.Format); }
                if (m.focus.Button(y += 46, "Multijoueur (2 joueurs)")) { setup.twoPlayers = true; Next(GameFlowState.Format); }
                break;
            case GameFlowState.League:
                GUI.Label(new Rect(Screen.width / 2f - 110, y, 260, 130), m.league.Table());
                if (m.focus.Button(y += 138, m.league.Round < 5 ? $"Jouer la journée {m.league.Round + 1}" : "Nouveau championnat"))
                {
                    if (m.league.Round < 5) m.league.Play(); else m.league.Restart();
                }
                break;
            case GameFlowState.Quarter:
                if (m.focus.Button(y, $"Roi du quartier : étape {Mathf.Min(m.king.Stage + 1, 10)}/10")) m.king.Start();
                d = m.focus.Cycle(y += 52, "Défi", m.challenges.Describe(challenge));
                challenge = Widgets.Wrap(challenge + d, m.Arenas.Length);
                if (m.focus.Button(y += 40, "Jouer ce défi"))
                {
                    setup.arena = challenge; setup.knockout = false; setup.twoPlayers = false;
                    m.StartMatch();
                }
                break;
            case GameFlowState.Format:
                if (m.focus.Cycle(y, "Format", setup.knockout ? "K.O." : "Match complet") != 0) setup.knockout = !setup.knockout;
                d = m.focus.Cycle(y += 34, setup.knockout ? "Buts" : "Durée", setup.knockout ? setup.goals.ToString() : setup.minutes + " minutes");
                if (d != 0 && setup.knockout) setup.goals = Widgets.Wrap(setup.goals - 1 + d, 10) + 1;
                else if (d != 0) setup.minutes = Widgets.Wrap(setup.minutes / 2 - 1 + d, 5) * 2 + 2;
                if (m.focus.Button(y += 46, "Suivant : stade")) { m.ShowArena(); Next(GameFlowState.Stadium); }
                break;
            case GameFlowState.Stadium:
                d = m.focus.Cycle(y, "Stade", m.Arenas[setup.arena]);
                if (d != 0) { setup.arena = Widgets.Wrap(setup.arena + d, m.Arenas.Length); m.ShowArena(); }
                if (!setup.twoPlayers)
                {
                    int level = m.focus.Cycle(y += 34, "Difficulté", new[] { "Facile", "Normal", "Difficile" }[m.config.difficulty]);
                    m.config.difficulty = Widgets.Wrap(m.config.difficulty + level, 3);
                }
                if (m.focus.Button(y += 46, "Suivant : ballon")) Next(GameFlowState.BallChoice);
                break;
            case GameFlowState.BallChoice:
                d = m.focus.Cycle(y, "Ballon", m.catalog.balls[setup.ball]);
                if (d != 0) { setup.ball = Widgets.Wrap(setup.ball + d, m.catalog.balls.Length); m.ShowArena(); }
                GUI.DrawTextureWithTexCoords(new Rect(Screen.width / 2f - 80, y += 40, 160, 200), m.PreviewTexture, new Rect(0.3f, 0, 0.4f, 1));
                if (m.focus.Button(y += 210, "Suivant : maillots")) Next(GameFlowState.Jerseys);
                break;
            case GameFlowState.Jerseys:
                for (int t = 0; t < 2; t++)
                {
                    d = m.focus.Cycle(y, "Maillot équipe " + (t + 1), m.catalog.jerseys[setup.jersey[t]].name);
                    if (d != 0)
                    {
                        int n = m.catalog.jerseys.Length;
                        setup.jersey[t] = Widgets.Wrap(setup.jersey[t] + d, n);
                        if (setup.jersey[t] == setup.jersey[1 - t]) setup.jersey[t] = Widgets.Wrap(setup.jersey[t] + d, n);
                        m.ShowArena();
                    }
                    d = m.focus.Cycle(y += 34, "Capitaine " + (t + 1), m.catalog.captains[setup.captain[t]].name);
                    if (d != 0) setup.captain[t] = Widgets.Wrap(setup.captain[t] + d, m.catalog.captains.Length);
                    y += 34;
                }
                GUI.DrawTexture(new Rect(Screen.width / 2f - 130, y, 260, 130), m.PreviewTexture);
                if (m.focus.Button(y += 135, "COUP D'ENVOI")) m.StartMatch();
                break;
            case GameFlowState.Settings:
                Widgets.QuickAudio(y, m);
                y += 126;
                Cursor(ref y);
                break;
            case GameFlowState.MainSettings:
                MainSettings(ref y);
                break;
            case GameFlowState.Calibration:
                Calibration(ref y);
                break;
            case GameFlowState.Assists:
                var s = m.settings;
                int aid = m.focus.Cycle(y, "Aide aux passes", new[] { "Désactivée", "Légère", "Assistée" }[s.passMode % 3]);
                if (aid != 0) { s.passMode = Widgets.Wrap(s.passMode + aid, 3); m.ApplySettings(); }
                if (Toggle(y += 36, "Défense assistée", s.assistDefense)) { s.assistDefense = !s.assistDefense; m.ApplySettings(); }
                if (Toggle(y += 36, "Récupération assistée", s.assistRecover)) { s.assistRecover = !s.assistRecover; m.ApplySettings(); }
                if (m.focus.Cycle(y += 36, "Défense joueur 1", s.defense1 == 0 ? "Classique" : "Tactique") != 0) { s.defense1 = 1 - s.defense1; m.ApplySettings(); }
                if (m.focus.Cycle(y += 36, "Défense joueur 2", s.defense2 == 0 ? "Classique" : "Tactique") != 0) { s.defense2 = 1 - s.defense2; m.ApplySettings(); }
                break;
        }
        if (m.focus.Button(y + 46, "Retour")) m.router.Back();
    }

    void MainSettings(ref float y)
    {
        var s = m.settings;
        string[] cameras = { "Street PSP", "Large 2J", "Haute" };
        int d = m.focus.Cycle(y, "Caméra", cameras[s.camera % 3]);
        if (d != 0) s.camera = Widgets.Wrap(s.camera + d, 3);
        if (Toggle(y += 34, "Replay de but", s.replay)) { s.replay = !s.replay; m.ApplySettings(); }
        int r = m.focus.Cycle(y += 34, "Ralentis de but", s.slowMotion ? "Activés" : "Désactivés");
        if (r != 0) s.slowMotion = !s.slowMotion;
        if (m.focus.Cycle(y += 34, "Plein écran", Screen.fullScreen ? "Oui" : "Non") != 0) Screen.fullScreen = !Screen.fullScreen;
        int q = m.focus.Cycle(y += 34, "Graphismes", QualitySettings.names[QualitySettings.GetQualityLevel()]);
        if (q != 0) QualitySettings.SetQualityLevel(Widgets.Wrap(QualitySettings.GetQualityLevel() + q, QualitySettings.names.Length), true);
        if (d != 0 || r != 0) m.ApplySettings();
        if (Toggle(y += 34, "Secousse réduite", s.reduceShake)) { s.reduceShake = !s.reduceShake; m.ApplySettings(); }
        y += 36;
        if (m.focus.Button(y, "Audio et curseur")) Next(GameFlowState.Settings);
        y += 42;
        if (m.focus.Button(new Rect(Screen.width / 2f - 260, y, 255, 34), "Calibrage manette")) Next(GameFlowState.Calibration);
        if (m.focus.Button(new Rect(Screen.width / 2f + 5, y, 255, 34), "Assistances IA")) Next(GameFlowState.Assists);
    }

    bool Toggle(float y, string label, bool on) => m.focus.Cycle(y, label, on ? "Activé" : "Désactivé") != 0;

    void Calibration(ref float y)
    {
        var s = m.settings;
        if (!pad.Capturing && m.focus.Button(y, buttonsPage ? "Voir les réglages du stick" : "Voir les boutons")) buttonsPage = !buttonsPage;
        y += 42;
        if (buttonsPage)
        {
            pad.Draw(y);
            y += 204;
        }
        else
        {
            var devices = PadReader.Devices();
            var d = PadReader.Get(0, s.device);
            int pick = m.focus.Cycle(y, "Manette", d == null ? "Aucune détectée" : d.displayName);
            if (pick != 0 && devices.Count > 0) s.device = Widgets.Wrap(s.device + pick, devices.Count);
            int l = m.focus.Cycle(y += 34, "Zone morte stick", s.deadLeft.ToString("0.00"));
            s.deadLeft = Mathf.Clamp(s.deadLeft + l * 0.05f, 0, 0.6f);
            int t = m.focus.Cycle(y += 34, "Seuil gâchette", s.deadTrigger.ToString("0.00"));
            s.deadTrigger = Mathf.Clamp(s.deadTrigger + t * 0.05f, 0.05f, 0.9f);
            if (Toggle(y += 34, "Inverser horizontal", s.invertX)) s.invertX = !s.invertX;
            if (Toggle(y += 34, "Inverser vertical", s.invertY)) s.invertY = !s.invertY;
            var stick = PadReader.Stick(d, s.deadLeft);
            GUI.Label(new Rect(Screen.width / 2f - 240, y += 34, 500, 24), $"Stick : {stick.x:0.00} ; {stick.y:0.00}");
        }
        m.focus.Locked = pad.Capturing;
        if (m.focus.Button(y += 24, "Réinitialiser"))
        {
            s.device = 0; s.deadLeft = 0.2f; s.deadTrigger = 0.3f; s.invertX = s.invertY = false;
            s.padMap = PadReader.Defaults(); m.ApplySettings();
        }
        y -= 4;
    }

    void Cursor(ref float y)
    {
        var s = m.settings;
        string[] styles = { "Classique", "Joga Bonito", "Contraste élevé" };
        int c = m.focus.Cycle(y, "Curseur", styles[s.cursor % 3]);
        s.cursor = Widgets.Wrap(s.cursor + c, 3);
        int size = m.focus.Cycle(y += 34, "Taille", s.cursorSize.ToString("0.0"));
        s.cursorSize = Mathf.Clamp(s.cursorSize + size * 0.1f, 0.6f, 1.6f);
        int o = m.focus.Cycle(y += 34, "Opacité", s.cursorOpacity.ToString("0.0"));
        s.cursorOpacity = Mathf.Clamp(s.cursorOpacity + o * 0.1f, 0.3f, 1f);
        if (c != 0 || size != 0 || o != 0) m.ApplySettings();
    }
}
