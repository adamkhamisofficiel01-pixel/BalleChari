using System.Collections.Generic;
using UnityEngine;

// Session : choix, navigation entre menu et match. Le dessin est dans UI/.
public partial class MatchManager
{
    public readonly MatchSessionConfig setup = new MatchSessionConfig();
    public readonly Catalog catalog = new Catalog();
    public readonly Dictionary<Footballer, int> scorers = new Dictionary<Footballer, int>();
    public readonly NavigationRouter router = new NavigationRouter();
    public readonly List<IMatchFeature> features = new List<IMatchFeature>();
    public GameSettingsData settings;
    public readonly Footballer[] captainPlayers = new Footballer[2];
    readonly GameObject[] caps = new GameObject[2];
    UiRoot ui;
    [System.NonSerialized] public Challenges challenges;
    [System.NonSerialized] public KingOfHood king;
   
    bool endSent;

    public string[] Arenas => arenas;
    public AudioHub Sound => sound;
    public Texture PreviewTexture => previewCam.targetTexture;
    public Score Score => score;
    public bool Ended => state == State.End;
    public bool Paused => paused;
    public string Message => message;
    public float TimeLeft => timeLeft;
    public int Half => half;

    void InitSession()
    {
        settings = GameSettingsData.Load();
        features.Add(new GoalSlowMotion(settings));
        var wall = new WallPass(this);
        challenges = new Challenges(this);
        king = new KingOfHood(this);
        wall.success = challenges.Wall;
        features.Add(wall);
        features.Add(challenges);
        features.Add(king);
        Ball.gameObject.AddComponent<BallContact>().wall = () => features.ForEach(f => f.WallBounce());
        ApplySettings();
        ui = new UiRoot(this);
    }

    public void ApplySettings()
    {
        sound.music = settings.musicOn ? settings.music : 0f;
        sound.effects = settings.effects;
        sound.voice = settings.voice;
        cameraView = settings.camera;
        settings.Save();
    }

    public void ShowArena() => LoadArena(setup.arena);

    public void StartMatch()
    {
        LoadArena(setup.arena);
        NewMatch();
        sound.Match(setup.arena);
        features.ForEach(f => f.MatchStarted());
    }

    public void ReturnToMenu(GameFlowState screen)
    {
        paused = false; Time.timeScale = 1f;
        features.ForEach(f => f.ResetState());
        state = State.Menu;
        router.Reset();
        if (screen != GameFlowState.Home) { router.Go(GameFlowState.Play); router.Go(screen); }
        sound.paused = false;
        sound.Menu();
    }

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
        Ball.GetComponent<Renderer>().material.mainTexture = Resources.Load<Texture2D>("Balls/" + setup.ball);
    }

    // Prévient les modules une seule fois à la fin d'un match.
    void WatchEnd()
    {
        if (state != State.End) { endSent = false; return; }
        if (endSent) return;
        endSent = true;
        features.ForEach(f => f.Ended(score.Blue, score.Red));
    }

    void OnGUI() => ui?.Draw();
}
