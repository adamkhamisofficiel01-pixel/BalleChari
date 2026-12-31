using System.Collections.Generic;
using UnityEngine;

public partial class MatchManager : MonoBehaviour
{
    public MatchConfig config = new MatchConfig();
    public readonly List<Footballer> players = new List<Footballer>();
    public Rigidbody Ball { get; private set; }
    public Footballer Owner { get; private set; }
    public float HeldTime => Time.time - takenAt;

    Score score = new Score();
    readonly KeyboardInput keyboard = new KeyboardInput(), keyboard2 = new KeyboardInput(true);
    Footballer controlled2;
    Transform marker2;
    float played;
    AudioHub sound;
    [System.NonSerialized] public int cameraView;
    public bool InMenu => state == State.Menu;
    public float PlayerSpread => setup.twoPlayers && controlled != null && controlled2 != null
        ? Mathf.Min(20f, Vector3.Distance(controlled.transform.position, controlled2.transform.position)) : 0;
    Footballer controlled, lastKicker;
    enum State { Kickoff, Playing, HalfTime, End, Menu, Replay }
    GameObject arena;
    State state;
    float stateUntil, timeLeft;
    int half = 1, side = 1;
    bool paused;
    string message = "";

    // Sens d'attaque : inversé à la mi-temps.
    public float Dir(int team) => (team == 0 ? 1 : -1) * side;
    Transform marker;
    float takenAt, kickedAt;

    // Démarre tout seul quand on appuie sur Play.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot() => new GameObject("Match").AddComponent<MatchManager>();

    void Start()
    {
        BuildField();
        BuildFence();
        for (int t = 0; t < 2; t++)
        {
            float s = t == 0 ? -1 : 1;
            Spawn(t, true, new Vector3(s * (config.length / 2 - 1), 0, 0));
            for (int i = 0; i < config.fieldPlayers; i++)
            {
                float z = Mathf.Lerp(-config.width * 0.38f, config.width * 0.38f, i / Mathf.Max(1f, config.fieldPlayers - 1f));
                Spawn(t, false, new Vector3(s * (i % 2 == 0 ? 6 : 12), 0, z));
            }
        }
        var b = Factory.Shape(PrimitiveType.Sphere, "Ballon", Vector3.up * 0.3f, Vector3.one * 0.6f, Color.white);
        Ball = b.AddComponent<Rigidbody>();
        Ball.mass = 0.4f;
        Ball.linearDamping = 0.6f;
        Ball.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

        var m = Factory.Shape(PrimitiveType.Cylinder, "Selection", Vector3.zero, new Vector3(1.6f, 0.02f, 1.6f), Color.green);
        Destroy(m.GetComponent<Collider>());
        marker = m.transform;
        var m2 = Factory.Shape(PrimitiveType.Cylinder, "Selection2", Vector3.down * 9, new Vector3(1.6f, 0.02f, 1.6f), new Color(1f, 0.5f, 0f));
        Destroy(m2.GetComponent<Collider>());
        marker2 = m2.transform;

        var cam = Camera.main != null ? Camera.main : new GameObject("Camera").AddComponent<Camera>();
        cam.transform.position = new Vector3(0, 24, -22);
        cam.transform.LookAt(Vector3.zero);
        cam.fieldOfView = 55;
        state = State.Menu;
        sound = gameObject.AddComponent<AudioHub>();
        BuildPreview();
        InitSession();
        LoadArena(setup.arena);
        sound.Menu();
    }

    // Pour ajouter un terrain : un nom ici et une ligne dans LoadArena.
    static readonly string[] arenas = System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Concat(
        new[] { "Banala Arena (Guéra)", "Terrain Bololo (N'Djamena)", "Tappi (Djambal Ngato)" },
        System.Linq.Enumerable.Select(ArenaProfile.All, a => a.name)));

    // Charge le décor choisi dans le menu.
    void LoadArena(int index)
    {
        var cam = Camera.main != null ? Camera.main : FindAnyObjectByType<Camera>();
        var rig = cam.GetComponent<CameraRig>();
        if (rig != null) DestroyImmediate(rig);
        if (arena != null) DestroyImmediate(arena);
        ApplyChoices();
        if (index == 0) { Arena.Build(this); arena = GameObject.Find("BanalaArena"); }
        else if (index == 1) arena = BololoArena.Build(this);
        else if (index == 2) arena = TappiArena.Build(this);
        else arena = WorldArena.Build(this, index - 3);
    }

    public int TotalGoals => score.Blue + score.Red;
    public float Elapsed => played;

    void NewMatch()
    {
        StopReplay();
        score = new Score();
        scorers.Clear(); played = 0; message = "";
        half = 1;
        if (side < 0) SwapSides();
        timeLeft = config.halfDuration;
        style[0].Reset(); style[1].Reset();
        Kickoff(0, "Coup d'envoi !");
    }

    void SwapSides()
    {
        side = -side;
        foreach (var p in players) p.home.x = -p.home.x;
    }

    void Kickoff(int team, string text)
    {
        state = State.Kickoff; stateUntil = Time.time + 2f; message = text;
        if (text != "BUT !") sound.Say("coup_envoi"); else { sound.Say("but"); sound.Goal(); }
        Owner = null; lastKicker = null; controlled = controlled2 = null;
        SetBallFree(true);
        Ball.linearVelocity = Vector3.zero; Ball.angularVelocity = Vector3.zero;
        Ball.position = Ball.transform.position = Vector3.up * 0.3f;
        foreach (var p in players) Place(p, p.home);
        var taker = players.Find(p => p.team == team && !p.keeper);
        Place(taker, new Vector3(-Dir(team) * 0.8f, 0, 0));
        taker.facing = Vector3.right * Dir(team);
    }

    void Place(Footballer p, Vector3 pos)
    {
        p.body.position = p.transform.position = pos + Vector3.up;
        p.body.linearVelocity = Vector3.zero;
        p.transform.localScale = Vector3.one;
        p.lunging = false; p.stunUntil = 0;
        p.blockUntil = p.jumpUntil = p.downUntil = p.acroUntil = 0; p.stamina = 1f; p.transform.rotation = Quaternion.identity; p.dodgeUntil = 0;
        specialUntil = 0;
        p.facing = Vector3.right * Dir(p.team);
    }

    void BuildField()
    {
        float L = config.length, W = config.width, G = config.goalWidth;
        Factory.Shape(PrimitiveType.Cube, "Sol", new Vector3(0, -0.5f, 0), new Vector3(L + 6, 1, W), new Color(0.25f, 0.27f, 0.3f));
        foreach (int z in new[] { -1, 1 })
            Wall(new Vector3(0, 0.5f, z * (W / 2 + 0.25f)), new Vector3(L + 6, 1, 0.5f));
        foreach (int x in new[] { -1, 1 })
        {
            float side = (W - G) / 2;
            foreach (int z in new[] { -1, 1 })
                Wall(new Vector3(x * (L / 2 + 0.25f), 0.5f, z * (G / 2 + side / 2)), new Vector3(0.5f, 1, side));
            Wall(new Vector3(x * (L / 2 + 3), 1.5f, 0), new Vector3(0.5f, 3, W));
        }
    }

    void Wall(Vector3 pos, Vector3 size) => Factory.Shape(PrimitiveType.Cube, "Mur", pos, size, Color.gray);

    void Spawn(int team, bool keeper, Vector3 home)
    {
        Color c = team == 0 ? (keeper ? Color.cyan : Color.blue) : (keeper ? Color.magenta : Color.red);
        var go = Factory.Shape(PrimitiveType.Capsule, "Joueur", home + Vector3.up, Vector3.one, c);
        var p = go.AddComponent<Footballer>();
        p.body = go.AddComponent<Rigidbody>();
        p.body.constraints = RigidbodyConstraints.FreezeRotation | RigidbodyConstraints.FreezePositionY;
        p.team = team; p.keeper = keeper; p.home = home;
        p.facing = team == 0 ? Vector3.right : Vector3.left;
        players.Add(p);
    }

    public Footballer Closest(int team, Vector3 point, Footballer except = null)
    {
        Footballer best = null; float min = float.MaxValue;
        foreach (var p in players)
        {
            if (p.team != team || p.keeper || p == except) continue;
            float d = (p.transform.position - point).sqrMagnitude;
            if (d < min) { min = d; best = p; }
        }
        return best;
    }

    void Update()
    {
        keyboard.canCharge = Attacking(0, controlled); keyboard2.canCharge = Attacking(1, controlled2);
        keyboard.Poll(); keyboard2.Poll();
        UpdatePreview();
        if (!paused) features.ForEach(x => x.Tick());
        WatchEnd();
        PlayReplay();
        focus.Poll();
        sound.paused = paused;
        bool start = PadReader.Pressed(0, PadButton.Start) || PadReader.Pressed(1, PadButton.Start);
        var k = UnityEngine.InputSystem.Keyboard.current;
        if ((start || (k != null && k.escapeKey.wasPressedThisFrame)) && state != State.End && state != State.Menu)
        {
            paused = !paused;
            Time.timeScale = paused ? 0 : 1;
            keyboard.Clear(); keyboard2.Clear();
        }
    }

    void FixedUpdate()
    {
        if (state == State.Replay) return;
        if (state != State.Playing) { Wait(); return; }
        Record();
        BendBall();

        played += Time.fixedDeltaTime;
        if (!setup.knockout) timeLeft -= Time.fixedDeltaTime;
        if (timeLeft <= 0)
        {
            state = half == 1 ? State.HalfTime : State.End;
            stateUntil = Time.time + 4f;
            message = half == 1 ? "Mi-temps" : "Fin du match";
            return;
        }

        foreach (var p in players) p.KeepInside(config.length / 2 - 0.5f, config.width / 2 - 0.5f);
        var human = keyboard.Read();
        var human2 = keyboard2.Read();
        controlled = Select(0, controlled, human.change);
        controlled2 = setup.twoPlayers ? Select(1, controlled2, human2.change) : null;

        foreach (var p in players)
        {
            bool isHuman = p == controlled || p == controlled2;
            var cmd = p == controlled ? human : p == controlled2 ? human2 : TeamAI.Decide(p, this);
            if (isHuman) cmd = Press(p, Assist(p, cmd));
            Pose(p);
            if (p.lunging) { Lunge(p); continue; }
            if (Time.time < p.stunUntil) { p.Move(Vector3.zero, 0); continue; }
            if (p.keeper && Dive(p)) continue;
            p.transform.localScale = Vector3.one;
            if (TryAerial(p, AutoAerial(p, cmd))) continue;
            if (Defend(p, cmd, isHuman ? config.playerSpeed : config.aiSpeed)) continue;
            if (TrySkill(p, cmd)) continue;
            if (Time.time < p.dodgeUntil)
            {
                p.transform.localScale = new Vector3(0.7f, 1, 0.7f);
                p.Move(p.facing, config.dribbleSpeed * (p.joga ? config.jogaSpeed : 1f));
                continue;
            }
            p.Move(cmd.move, RunSpeed(p, cmd, p.speedMul * (p.keeper ? config.keeperSpeed : isHuman ? config.playerSpeed : config.aiSpeeds[p.team == 1 ? config.difficulty : 1])));
            if (Owner == p && (cmd.shoot || cmd.pass))
            {
                Kick(p, cmd.shoot, isHuman ? cmd.power : 0.6f);
                if (p == controlled) keyboard.Consume(); else if (p == controlled2) keyboard2.Consume();
            }
            else if (cmd.cross && Owner == p)
            {
                Cross(p, isHuman ? cmd.power : 0.5f);
                if (p == controlled) keyboard.Consume(); else if (p == controlled2) keyboard2.Consume();
            }
            else if (cmd.tackle && Owner != null && Owner.team != p.team && !p.keeper && !cmd.slide) StandTackle(p);
            else if (cmd.slide && Owner != p && !p.keeper && Time.time >= p.tackleReady)
            {
                p.tackleReady = Time.time + config.tackleCooldown;
                p.lunging = true;
                p.lungeUntil = Time.time + config.tackleTime;
            }
        }

        TakeBall();
        if (Owner != null)
        {
            Vector3 pos = Owner.transform.position + Owner.facing * 0.9f + Vector3.down * 0.7f;
            pos.z = Mathf.Clamp(pos.z, -config.width / 2 + 0.3f, config.width / 2 - 0.3f);
            Ball.position = pos;
        }
        Ball.GetComponent<Renderer>().material.color = Time.time < specialUntil ? new Color(1f, 0.5f, 0f) : Color.white;
        Contain();
        CheckGoal();
    }

    void Wait()
    {
        keyboard.Clear(); keyboard2.Clear();
        foreach (var p in players) p.body.linearVelocity = Vector3.zero;
        if (!Ball.isKinematic) Ball.linearVelocity = Vector3.zero;
        if (state == State.End || state == State.Menu || Time.time < stateUntil) return;
        if (state == State.Kickoff) { state = State.Playing; message = ""; return; }
        half = 2;
        SwapSides();
        timeLeft = config.halfDuration;
        Kickoff(1, "2e mi-temps");
    }

    Footballer Select(int team, Footballer current, bool change)
    {
        if (Owner != null && Owner.team == team) return Owner;
        if (current == null) return Closest(team, Ball.position);
        return change ? Closest(team, Ball.position, current) : current;
    }

    void Lunge(Footballer p)
    {
        p.Move(p.facing, config.tackleSpeed);
        Vector3 d = p.transform.position - Ball.position; d.y = 0;
        if (Owner != null && Owner.team != p.team && !Owner.keeper && d.magnitude < config.tackleReach * (Owner.joga ? config.jogaProtect : 1f) && Time.time < Owner.dodgeUntil)
        {
            // Tacle esquivé : bonus de style.
            style[Owner.team].Add(20);
            p.lunging = false; p.stunUntil = Time.time + config.tackleStun;
        }
        else if (Owner != null && Owner.team != p.team && !Owner.keeper && d.magnitude < config.tackleReach * (Owner.joga ? config.jogaProtect : 1f))
        {
            style[p.team].Add(10);
            Owner.stunUntil = Time.time + 0.5f;
            Owner = p; takenAt = Time.time;
            p.lunging = false;
        }
        else if (Time.time >= p.lungeUntil)
        {
            p.lunging = false;
            if (Owner != p) p.stunUntil = p.downUntil = Time.time + config.tackleStun;
        }
    }

    // Plongeon quand un ballon rapide arrive vers le but.
    bool Dive(Footballer k)
    {
        if (Owner != null || Time.time < specialUntil || Time.time - kickedAt < config.keeperReaction) return false;
        Vector3 v = Ball.linearVelocity, b = Ball.position, pos = k.transform.position;
        if (v.x * Dir(k.team) > -6f || Mathf.Abs(b.x - pos.x) > 8f) return false;
        float t = Mathf.Max(0, (pos.x - b.x) / v.x);
        float z = b.z + v.z * t;
        if (Mathf.Abs(z) > config.goalWidth / 2 + 0.5f) return false;
        float gap = z - pos.z;
        k.body.linearVelocity = Vector3.forward * Mathf.Clamp(gap * 10f, -config.diveSpeed, config.diveSpeed);
        k.transform.localScale = new Vector3(1, 1, Mathf.Abs(gap) > 0.4f ? 1.8f : 1f);
        return true;
    }

    void TakeBall()
    {
        foreach (var p in players)
        {
            if (p == Owner || Time.time < p.stunUntil || p.lunging && Owner != null || (p == lastKicker && Time.time - kickedAt < 0.35f)) continue;
            if (Owner != null && (!p.keeper || Owner.team == p.team || Owner.keeper || HeldTime < config.protectTime)) continue;
            if (!p.keeper && Ball.position.y > 1.3f) continue;   // ballon aérien : tête ou reprise
            Vector3 d = p.transform.position - Ball.position; d.y = 0;
            if (d.magnitude > config.controlRadius * (p.joga ? config.jogaControl : 1f)) continue;
            if (lastKicker != null && lastKicker != p && lastKicker.team == p.team) style[p.team].Add(5);
            features.ForEach(x => x.Received(p, lastKicker));
            lastKicker = null;
            Owner = p; takenAt = Time.time;
            SetBallFree(false);
            return;
        }
    }

    void Kick(Footballer p, bool shoot, float power = 0.6f)
    {
        Vector3 dir = p.facing;
        bool human = p == controlled || p == controlled2;
        if (shoot)
        {
            // Tir toujours cadré : le joueur se retourne vers le but adverse.
            var aim = new Vector3(Dir(p.team) * config.length / 2, 0, Mathf.Clamp(p.facing.z, -1f, 1f) * config.goalWidth * 0.35f);
            dir = aim - p.transform.position; dir.y = 0; dir.Normalize();
            p.facing = dir;
        }
        float reach = 0;
        int mode = human ? settings.passMode : 2;
        if (!shoot && mode > 0)
        {
            // Passe vers le coéquipier le mieux placé dans la direction du regard.
            float best = float.MinValue; float forward = Dir(p.team);
            foreach (var mate in players)
            {
                if (mate.team != p.team || mate == p || mate.keeper) continue;
                Vector3 to = mate.transform.position - p.transform.position;
                float s = Vector3.Dot(to.normalized, p.facing) * 10 + to.x * forward * 0.3f - to.magnitude * 0.2f;
                foreach (var o in players)
                {
                    if (o.team == p.team) continue;
                    Vector3 rel = o.transform.position - p.transform.position;
                    float t = Mathf.Clamp01(Vector3.Dot(rel, to) / to.sqrMagnitude);
                    if ((rel - to * t).magnitude < 1.2f) s -= 6f;   // risque d'interception
                }
                if (s > best) { best = s; dir = to + mate.body.linearVelocity * (to.magnitude / 16f); reach = dir.magnitude; }
            }
        }
        dir.y = 0; dir.Normalize();
        if (mode == 1 && reach > 0) dir = Vector3.Slerp(p.facing, dir, 0.5f).normalized;   // aide légère
        Release(p);
        Ball.position = p.transform.position + dir * 1.2f + Vector3.down * 0.7f;
        if (shoot && power > 0.95f) dir = Quaternion.Euler(0, Random.Range(-3f, 3f), 0) * dir;   // surcharge : dévissage
        float speed = shoot ? Mathf.Lerp(14f, 27f, power) * p.shotMul : PassSpeed(reach, power, mode);
        Ball.linearVelocity = dir * speed + Vector3.up * (shoot ? power * power * 4f : 0f);
        StyleKick(p, dir, shoot, power);
        if (shoot) AutoBlock(p, dir);
    }

    void Release(Footballer p)
    {
        Owner = null; lastKicker = p; kickedAt = Time.time;
        p.kickAt = Time.time;
        SetBallFree(true);
    }

    void SetBallFree(bool free)
    {
        if (!free && !Ball.isKinematic) { Ball.linearVelocity = Vector3.zero; Ball.angularVelocity = Vector3.zero; }
        Ball.isKinematic = !free;
        Ball.GetComponent<Collider>().enabled = free;
    }

    void CheckGoal()
    {
        Vector3 b = Ball.position;
        if (Mathf.Abs(b.x) < config.length / 2 + 0.3f || Mathf.Abs(b.z) > config.goalWidth / 2) return;
        int scorer = b.x * Dir(0) > 0 ? 0 : 1;
        score.Goal(scorer);
        features.ForEach(x => x.Goal(scorer));
        var author = Owner != null ? Owner : lastKicker;
        if (author != null && author.team == scorer) { scorers.TryGetValue(author, out int n); scorers[author] = n + 1; }
        if (setup.knockout && (score.Blue >= setup.goals || score.Red >= setup.goals))
        {
            state = State.End; message = "K.O. !"; { sound.Say("but"); sound.Goal(); }
            Owner = null; SetBallFree(true);
            Ball.linearVelocity = Vector3.zero;
            Ball.position = Vector3.up * 0.3f;
            return;
        }
        if (header != null && header == author) OnHeaderGoal?.Invoke(header);
        header = null;
        if (StartReplay(1 - scorer)) { sound.Say("but"); sound.Goal(); return; }
        Kickoff(1 - scorer, "BUT !");
    }

    void LateUpdate()
    {
        if (controlled != null) marker.position = controlled.transform.position + Vector3.down * 0.95f;
        marker2.position = controlled2 != null ? controlled2.transform.position + Vector3.down * 0.95f : Vector3.down * 9;
    }
}
