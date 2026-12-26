using UnityEngine;

// Décor de Banala Arena (Guéra, Tchad). Un nouveau terrain = un nouveau fichier comme celui-ci.
public class Arena : MonoBehaviour
{
    MatchManager match;
    Transform[] goats = new Transform[5];
    readonly System.Collections.Generic.List<Transform> crowd = new System.Collections.Generic.List<Transform>();
    int goals; float cheerUntil;

    public static void Build(MatchManager m) => new GameObject("BanalaArena").AddComponent<Arena>().Init(m);

    static Color C(float r, float g, float b) => new Color(r, g, b);

    // Forme décorative, sans collision.
    GameObject Deco(PrimitiveType type, Vector3 pos, Vector3 scale, Color color, Transform parent = null)
    {
        var go = Factory.Shape(type, "Decor", pos, scale, color);
        Destroy(go.GetComponent<Collider>());
        go.transform.SetParent(parent != null ? parent : transform, true);
        return go;
    }

    void Init(MatchManager m)
    {
        match = m;
        goals = m.TotalGoals;
        float L = m.config.length, W = m.config.width, G = m.config.goalWidth;

        // Les murs gardent leurs collisions ; on change seulement leur apparence.
        foreach (var r in FindObjectsByType<Renderer>())
        {
            if (r.name == "Sol") r.material.color = C(0.55f, 0.55f, 0.54f);          // ciment
            if (r.name != "Mur") continue;
            r.material.color = C(0.42f, 0.38f, 0.35f);                               // granite
            if (r.transform.localScale.y > 2) r.enabled = false;                     // derrière les buts : filet
        }
        Deco(PrimitiveType.Cube, new Vector3(0, -1.1f, 0), new Vector3(9000, 1, 9000), C(0.55f, 0.4f, 0.27f));

        // Lignes blanches
        Line(0, 0, 0.15f, W);
        foreach (int s in new[] { -1, 1 })
        {
            Line(0, s * (W / 2 - 0.4f), L, 0.15f);
            Line(s * L / 2, 0, 0.15f, W);
            Line(s * (L / 2 - 6), 0, 0.15f, 12);
            Line(s * (L / 2 - 3), 6, 6, 0.15f);
            Line(s * (L / 2 - 3), -6, 6, 0.15f);
        }
        for (int i = 0; i < 40; i++)
        {
            float a = i * Mathf.PI / 20;
            Line(Mathf.Cos(a) * 4, Mathf.Sin(a) * 4, 0.3f, 0.3f);
        }

        // Buts : poteaux et filet usé
        foreach (int s in new[] { -1, 1 })
        {
            float x = s * L / 2;
            foreach (int z in new[] { -1, 1 })
                Deco(PrimitiveType.Cube, new Vector3(x, 1.2f, z * G / 2), new Vector3(0.25f, 2.4f, 0.25f), Color.white);
            Deco(PrimitiveType.Cube, new Vector3(x, 2.4f, 0), new Vector3(0.25f, 0.25f, G), Color.white);
            for (float z = -G / 2; z <= G / 2; z += 0.6f)
                Deco(PrimitiveType.Cube, new Vector3(x + s * 2.5f, 1.1f, z), new Vector3(0.04f, Random.Range(1.7f, 2.2f), 0.04f), C(0.75f, 0.72f, 0.65f));
            for (float y = 0.4f; y < 2.3f; y += 0.45f)
                Deco(PrimitiveType.Cube, new Vector3(x + s * 2.5f, y, 0), new Vector3(0.04f, 0.04f, G), C(0.75f, 0.72f, 0.65f));
        }

        // Grillage au-dessus du mur du fond, puis supporters
        float back = W / 2 + 0.25f;
        for (float x = -L / 2 - 3; x <= L / 2 + 3; x += 1f)
            Deco(PrimitiveType.Cube, new Vector3(x, 1.7f, back), new Vector3(0.05f, 1.4f, 0.05f), C(0.3f, 0.3f, 0.32f));
        Deco(PrimitiveType.Cube, new Vector3(0, 2.4f, back), new Vector3(L + 6, 0.08f, 0.08f), C(0.3f, 0.3f, 0.32f));
        for (int i = 0; i < 70; i++)
            Person(new Vector3(Random.Range(-L / 2 - 2, L / 2 + 2), 0, back + Random.Range(1f, 4f)), 1f);
        for (int i = 0; i < 45; i++)   // côté caméra, un peu plus petits pour ne pas cacher le jeu
            Person(new Vector3(Random.Range(-L / 2 - 2, L / 2 + 2), 0, -back - Random.Range(1.2f, 3.5f)), 0.85f);
        foreach (int s in new[] { -1, 1 })   // derrière les buts
        {
            for (int i = 0; i < 30; i++)
                Person(new Vector3(s * (L / 2 + Random.Range(4.2f, 7f)), 0, Random.Range(-W / 2, W / 2)), 1f);
            for (float z = -W / 2; z <= W / 2; z += 1f)
                if (Mathf.Abs(z) > G / 2)
                    Deco(PrimitiveType.Cube, new Vector3(s * (L / 2 + 0.25f), 1.7f, z), new Vector3(0.05f, 1.4f, 0.05f), C(0.3f, 0.3f, 0.32f));
        }
        for (float x = -L / 2; x <= L / 2; x += 2f)
            Deco(PrimitiveType.Cube, new Vector3(x, 1.2f, -back), new Vector3(0.05f, 0.5f, 0.05f), C(0.3f, 0.3f, 0.32f));
        Deco(PrimitiveType.Cube, new Vector3(0, 1.45f, -back), new Vector3(L, 0.05f, 0.05f), C(0.3f, 0.3f, 0.32f));

        // Rochers de granite avec des enfants assis dessus
        for (int i = 0; i < 16; i++)
        {
            var pos = new Vector3(-30 + i * 4 + Random.Range(-1f, 1f), 0, back + Random.Range(6f, 9f));
            float h = Random.Range(1.5f, 3.5f);
            Deco(PrimitiveType.Sphere, pos, new Vector3(h * 1.6f, h * 1.3f, h), C(0.5f, 0.43f, 0.38f) * Random.Range(0.85f, 1.1f));
            if (i % 2 == 0) Person(pos + Vector3.up * h * 0.6f, 0.6f);
        }

        // Chèvres au bord du terrain
        for (int i = 0; i < goats.Length; i++)
        {
            var goat = new GameObject("Chevre").transform;
            goat.SetParent(transform);
            goat.position = new Vector3(-24 + i * 1.7f, 0, back + 4.5f);
            var col = i % 2 == 0 ? Color.white : C(0.35f, 0.22f, 0.14f);
            Deco(PrimitiveType.Cube, goat.position + Vector3.up * 0.7f, new Vector3(1, 0.55f, 0.45f), col, goat);
            Deco(PrimitiveType.Cube, goat.position + new Vector3(0.6f, 1.1f, 0), Vector3.one * 0.35f, col, goat);
            foreach (float dx in new[] { -0.35f, 0.35f })
                Deco(PrimitiveType.Cube, goat.position + new Vector3(dx, 0.22f, 0), new Vector3(0.12f, 0.45f, 0.3f), col, goat);
            goats[i] = goat;
        }

        // Montagnes : à des centaines de mètres puis à des kilomètres
        // Trois anneaux qui se chevauchent sur 360° : aucun vide à l'horizon
        Ring(2400, 24, 430, 620, 0.75f);
        Ring(1500, 22, 190, 330, 0.85f);
        Ring(850, 18, 70, 170, 1f);
        Clouds();
        Panel(new Vector3(L / 2 + 3, 3.6f, W / 2 - 2));

        // Fin de matinée sous un ciel sombre
        var sun = FindAnyObjectByType<Light>();
        if (sun != null)
        {
            sun.transform.rotation = Quaternion.Euler(32, -55, 0);
            sun.color = C(0.92f, 0.9f, 0.86f); sun.intensity = 0.9f; sun.shadows = LightShadows.Soft;
        }
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = C(0.5f, 0.52f, 0.56f);

        var cam = Camera.main != null ? Camera.main : FindAnyObjectByType<Camera>();
        cam.gameObject.AddComponent<CameraRig>().match = m;
        cam.farClipPlane = 12000;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = C(0.45f, 0.48f, 0.53f);

    }

    void Line(float x, float z, float sx, float sz) =>
        Deco(PrimitiveType.Cube, new Vector3(x, 0.01f, z), new Vector3(sx, 0.02f, sz), Color.white);

    void Person(Vector3 pos, float size)
    {
        var p = new GameObject("Supporter").transform;
        p.SetParent(transform);
        p.position = pos;
        Deco(PrimitiveType.Capsule, pos + Vector3.up * 0.8f * size, new Vector3(0.6f, 0.8f, 0.6f) * size,
            Random.ColorHSV(0, 1, 0.4f, 0.9f, 0.4f, 0.95f), p);
        Deco(PrimitiveType.Sphere, pos + Vector3.up * 1.85f * size, Vector3.one * 0.45f * size, C(0.3f, 0.19f, 0.12f), p);
        crowd.Add(p);
    }

    GameObject Picture(Texture2D tex, Vector3 pos, Vector3 scale, Color tint)
    {
        var q = Deco(PrimitiveType.Quad, pos, scale, Color.white);
        q.GetComponent<Renderer>().material = new Material(Shader.Find("Sprites/Default")) { mainTexture = tex, color = tint };
        return q;
    }

    GameObject Mountain(string name, Vector3 pos, float height, float clarity)
    {
        var tex = Resources.Load<Texture2D>("Arena/" + name);
        if (tex == null) { Debug.LogWarning("Image manquante : " + name); return null; }
        tex.wrapMode = TextureWrapMode.Clamp;
        var tint = Color.Lerp(C(0.55f, 0.6f, 0.68f), C(0.82f, 0.82f, 0.84f), (clarity - 0.75f) * 4);
        pos.y = height / 2 - 2;
        return Picture(tex, pos, new Vector3(height, height, 1), tint);
    }

    void Ring(float radius, int count, float minHeight, float maxHeight, float clarity)
    {
        string[] names = { "massif", "mesa", "pic" };
        float step = 360f / count;
        float width = 2 * Mathf.PI * radius / count * 1.9f;   // chevauchement
        for (int i = 0; i < count; i++)
        {
            float a = i * step + radius % step;
            float height = Random.Range(minHeight, maxHeight);
            var q = Mountain(names[(i + count) % 3], Quaternion.Euler(0, a, 0) * Vector3.forward * radius, height, clarity);
            if (q == null) continue;
            q.transform.localScale = new Vector3(width, height, 1);
            q.transform.rotation = Quaternion.Euler(0, a, 0);
        }
    }

    void Clouds()
    {
        var tex = new Texture2D(256, 128) { wrapMode = TextureWrapMode.Clamp };
        for (int x = 0; x < 256; x++)
            for (int y = 0; y < 128; y++)
            {
                float n = Mathf.PerlinNoise(x / 40f, y / 14f);
                tex.SetPixel(x, y, new Color(0.25f, 0.27f, 0.32f, Mathf.Clamp01((n - 0.3f) * 1.8f)));
            }
        tex.Apply();
        Picture(tex, new Vector3(0, 800, 4000), new Vector3(11000, 1500, 1), Color.white);
    }

    void Panel(Vector3 pos)
    {
        var rot = Quaternion.Euler(0, 30, 0);
        Deco(PrimitiveType.Cube, pos + rot * Vector3.forward * 0.2f, new Vector3(9, 2, 0.2f), C(0.55f, 0.16f, 0.1f)).transform.rotation = rot;
        var text = new GameObject("Panneau").AddComponent<TextMesh>();
        text.transform.SetParent(transform);
        text.transform.SetPositionAndRotation(pos, rot);
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.GetComponent<MeshRenderer>().material = text.font.material;
        text.text = "BANALA ARENA";
        text.fontSize = 100; text.characterSize = 0.1f;
        text.anchor = TextAnchor.MiddleCenter;
        text.color = C(1f, 0.85f, 0.35f);
    }

    void Update()
    {
        if (match.TotalGoals != goals) { goals = match.TotalGoals; if (goals > 0) cheerUntil = Time.time + 3f; }
        for (int i = 0; i < crowd.Count; i++)
        {
            var pos = crowd[i].localPosition;
            float jump = Time.time < cheerUntil ? Mathf.Abs(Mathf.Sin(Time.time * 9 + i)) * 0.6f : 0;
            crowd[i].localPosition = new Vector3(pos.x, crowdBase(i, pos.y) + jump, pos.z);
        }
        for (int i = 0; i < goats.Length; i++)
            goats[i].position += Vector3.right * Mathf.Sin(Time.time * 0.3f + i) * 0.4f * Time.deltaTime;

    }

    readonly System.Collections.Generic.Dictionary<int, float> bases = new System.Collections.Generic.Dictionary<int, float>();
    float crowdBase(int i, float y)
    {
        if (!bases.ContainsKey(i)) bases[i] = y;
        return bases[i];
    }

    // Rafales de vent légères sur un ballon libre.
    void FixedUpdate()
    {
        var ball = match.Ball;
        if (ball != null && !ball.isKinematic && ball.linearVelocity.sqrMagnitude > 4)
            ball.AddForce(Vector3.forward * (Mathf.PerlinNoise(Time.time * 0.2f, 0) - 0.5f) * 1.2f, ForceMode.Acceleration);
    }
}
