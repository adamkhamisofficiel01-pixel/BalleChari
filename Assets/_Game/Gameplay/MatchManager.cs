using System.Collections.Generic;
using UnityEngine;

public class MatchManager : MonoBehaviour
{
    public MatchConfig config = new MatchConfig();
    public readonly List<Footballer> players = new List<Footballer>();
    public Rigidbody Ball { get; private set; }
    public Footballer Owner { get; private set; }
    public float HeldTime => Time.time - takenAt;

    readonly Score score = new Score();
    readonly KeyboardInput keyboard = new KeyboardInput();
    Footballer controlled, lastKicker;
    Transform referee, marker;
    float takenAt, kickedAt;

    // Démarre tout seul quand on appuie sur Play.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot() => new GameObject("Match").AddComponent<MatchManager>();

    void Start()
    {
        BuildField();
        for (int t = 0; t < 2; t++)
        {
            float s = t == 0 ? -1 : 1;
            Spawn(t, true, new Vector3(s * (config.length / 2 - 1), 0, 0));
            for (int i = 0; i < config.fieldPlayers; i++)
            {
                float z = Mathf.Lerp(-config.width * 0.38f, config.width * 0.38f, i / Mathf.Max(1f, config.fieldPlayers - 1f));
                Spawn(t, false, new Vector3(s * (i % 2 == 0 ? 5 : 10), 0, z));
            }
        }
        var b = Factory.Shape(PrimitiveType.Sphere, "Ballon", Vector3.up * 0.3f, Vector3.one * 0.6f, Color.white);
        Ball = b.AddComponent<Rigidbody>();
        Ball.mass = 0.4f;
        Ball.linearDamping = 0.6f;
        Ball.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

        var r = Factory.Shape(PrimitiveType.Capsule, "Arbitre", new Vector3(0, 1, 5), Vector3.one * 0.9f, Color.yellow);
        Destroy(r.GetComponent<Collider>());
        referee = r.transform;
        var m = Factory.Shape(PrimitiveType.Sphere, "Selection", Vector3.zero, Vector3.one * 0.4f, Color.green);
        Destroy(m.GetComponent<Collider>());
        marker = m.transform;

        var cam = Camera.main != null ? Camera.main : new GameObject("Camera").AddComponent<Camera>();
        cam.transform.position = new Vector3(0, 24, -22);
        cam.transform.LookAt(Vector3.zero);
        cam.fieldOfView = 55;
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

    void Update() => keyboard.Poll();

    void FixedUpdate()
    {
        controlled = Owner != null && Owner.team == 0 ? Owner : Closest(0, Ball.position);
        var human = keyboard.Read();

        foreach (var p in players)
        {
            bool isHuman = p == controlled;
            var cmd = isHuman ? human : TeamAI.Decide(p, this);
            p.Move(cmd.move, p.keeper ? config.keeperSpeed : isHuman ? config.playerSpeed : config.aiSpeed);
            if (Owner == p && (cmd.shoot || cmd.pass)) Kick(p, cmd.shoot);
        }

        TakeBall();
        if (Owner != null) Ball.position = Owner.transform.position + Owner.facing * 0.9f + Vector3.down * 0.7f;
        CheckGoal();
    }

    void TakeBall()
    {
        foreach (var p in players)
        {
            if (p == Owner || (p == lastKicker && Time.time - kickedAt < 0.35f)) continue;
            if (Owner != null && (Owner.team == p.team || Owner.keeper || HeldTime < config.protectTime)) continue;
            Vector3 d = p.transform.position - Ball.position; d.y = 0;
            if (d.magnitude > config.controlRadius) continue;
            Owner = p; takenAt = Time.time;
            SetBallFree(false);
            return;
        }
    }

    void Kick(Footballer p, bool shoot)
    {
        Vector3 dir = p.facing;
        if (!shoot)
        {
            // Passe vers le coéquipier le mieux placé dans la direction du regard.
            float best = float.MinValue; float forward = p.team == 0 ? 1 : -1;
            foreach (var mate in players)
            {
                if (mate.team != p.team || mate == p || mate.keeper) continue;
                Vector3 to = mate.transform.position - p.transform.position;
                float s = Vector3.Dot(to.normalized, p.facing) * 10 + to.x * forward * 0.3f - to.magnitude * 0.2f;
                if (s > best) { best = s; dir = to; }
            }
        }
        dir.y = 0; dir.Normalize();
        Release(p);
        Ball.position = p.transform.position + dir * 1.2f + Vector3.down * 0.7f;
        Ball.linearVelocity = dir * (shoot ? config.shootSpeed : config.passSpeed);
    }

    void Release(Footballer p)
    {
        Owner = null; lastKicker = p; kickedAt = Time.time;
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
        score.Goal(b.x > 0 ? 0 : 1);
        Owner = null; lastKicker = null;
        SetBallFree(true);
        Ball.linearVelocity = Vector3.zero; Ball.angularVelocity = Vector3.zero;
        Ball.position = Vector3.up * 0.3f;
        Ball.transform.position = Ball.position;
        foreach (var p in players)
        {
            p.body.position = p.home + Vector3.up;
            p.transform.position = p.body.position;
            p.body.linearVelocity = Vector3.zero;
        }
    }

    void LateUpdate()
    {
        Vector3 goal = new Vector3(Ball.position.x - 3, 1, Mathf.Clamp(Ball.position.z + 5, -10, 10));
        referee.position = Vector3.MoveTowards(referee.position, goal, 4 * Time.deltaTime);
        if (controlled != null) marker.position = controlled.transform.position + Vector3.up * 1.6f;
    }

    void OnGUI()
    {
        var style = new GUIStyle(GUI.skin.label) { fontSize = 28, alignment = TextAnchor.MiddleCenter };
        GUI.Label(new Rect(0, 10, Screen.width, 40), $"BALLE CHARI  |  BLEUS {score.Blue} - {score.Red} ROUGES", style);
    }
}
