using System.Collections.Generic;
using UnityEngine;

// Socle commun des stades du monde + repères propres à chaque ville.
public class WorldArena : MonoBehaviour
{
    MatchManager match;
    ArenaProfile look;
    readonly List<(Transform t, float y)> crowd = new List<(Transform, float)>();
    int goals; float cheerUntil;

    public static GameObject Build(MatchManager m, int index)
    {
        var a = new GameObject("WorldArena").AddComponent<WorldArena>();
        a.Init(m, index);
        return a.gameObject;
    }

    static Color C(float r, float g, float b) => new Color(r, g, b);
    static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

    GameObject Deco(PrimitiveType type, Vector3 pos, Vector3 scale, Color color, Transform parent = null)
    {
        var go = Factory.Shape(type, "Decor", pos, scale, color);
        Destroy(go.GetComponent<Collider>());
        go.transform.SetParent(parent != null ? parent : transform, true);
        return go;
    }

    GameObject Box(float x, float y, float z, float sx, float sy, float sz, Color c) => Deco(PrimitiveType.Cube, V(x, y, z), V(sx, sy, sz), c);
    GameObject Ball(Vector3 p, Vector3 s, Color c) => Deco(PrimitiveType.Sphere, p, s, c);

    void Beam(Vector3 a, Vector3 b, float width, Color color)
    {
        var go = Deco(PrimitiveType.Cylinder, (a + b) / 2, V(width, (b - a).magnitude / 2, width), color);
        go.transform.rotation = Quaternion.FromToRotation(Vector3.up, b - a);
    }

    // Couleur vive non éclairée (néons, fenêtres la nuit).
    void Glow(GameObject go)
    {
        var mat = go.GetComponent<Renderer>().material;
        var c = mat.color;
        mat.shader = Shader.Find("Sprites/Default");
        mat.color = c;
    }

    void Init(MatchManager m, int index)
    {
        match = m; goals = m.TotalGoals;
        look = ArenaProfile.All[index];
        float L = m.config.length, W = m.config.width, G = m.config.goalWidth, back = W / 2 + 0.25f;

        foreach (var r in FindObjectsByType<Renderer>())
        {
            if (r.name == "Sol") r.material.color = look.floor;
            if (r.name != "Mur") continue;
            r.material.color = look.wall;
            if (r.transform.localScale.y > 2) r.enabled = false;
        }
        Box(0, -1.1f, 0, 2000, 1, 2000, look.ground);

        foreach (int s in new[] { -1, 1 })
        {
            float x = s * L / 2;
            Box(x, 0.01f, 0, 0.15f, 0.02f, W, Color.white);
            Box(0, 0.01f, s * (W / 2 - 0.4f), L, 0.02f, 0.15f, Color.white);
            Box(s * (L / 2 - 6), 0.01f, 0, 0.15f, 0.02f, 12, Color.white);
            foreach (int z in new[] { -6, 6 }) Box(s * (L / 2 - 3), 0.01f, z, 6, 0.02f, 0.15f, Color.white);
            foreach (int z in new[] { -1, 1 }) Box(x, 1.2f, z * G / 2, 0.25f, 2.4f, 0.25f, Color.white);
            Box(x, 2.4f, 0, 0.25f, 0.25f, G, Color.white);
            for (float z = -G / 2; z <= G / 2; z += 0.6f) Beam(V(x, 2.4f, z), V(x + s * 2.4f, 0, z), 0.04f, Color.white);
        }
        Box(0, 0.01f, 0, 0.15f, 0.02f, W, Color.white);
        for (int i = 0; i < 40; i++)
            Box(Mathf.Cos(i * Mathf.PI / 20) * 4, 0.01f, Mathf.Sin(i * Mathf.PI / 20) * 4, 0.3f, 0.02f, 0.3f, Color.white);
        for (float x = -L / 2; x <= L / 2; x += 1.2f) Box(x, 1.7f, back, 0.05f, 1.4f, 0.05f, C(0.25f, 0.26f, 0.28f));
        Box(0, 2.4f, back, L, 0.07f, 0.07f, C(0.25f, 0.26f, 0.28f));

        for (int i = 0; i < 60; i++) Fan(V(Random.Range(-L / 2, L / 2), 0, back + Random.Range(1f, 4f)), 1f);
        for (int i = 0; i < 26; i++) Fan(V(Random.Range(-L / 2, L / 2), 0, -back - Random.Range(1.2f, 3f)), 0.85f);
        foreach (int s in new[] { -1, 1 })
            for (int i = 0; i < 18; i++) Fan(V(s * (L / 2 + Random.Range(3.5f, 6f)), 0, Random.Range(-W / 2, W / 2)), 1f);

        switch (index)
        {
            case 0: Rio(); break;
            case 1: BuenosAires(); break;
            case 2: Miami(); break;
            case 3: NewYork(); break;
            case 4: Paris(); break;
            case 5: Tokyo(); break;
            default: Istanbul(); break;
        }

        var sun = FindAnyObjectByType<Light>();
        if (sun != null)
        {
            sun.transform.rotation = Quaternion.Euler(look.sunAngle, -40, 0);
            sun.color = look.sun; sun.intensity = look.sunPower; sun.shadows = LightShadows.Soft;
        }
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = look.ambient;
        var cam = Camera.main != null ? Camera.main : FindAnyObjectByType<Camera>();
        cam.gameObject.AddComponent<CameraRig>().match = m;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = look.sky;
        cam.farClipPlane = 3000;
    }

    void Fan(Vector3 pos, float size)
    {
        var p = new GameObject("Supporter").transform;
        p.SetParent(transform);
        p.position = pos;
        Deco(PrimitiveType.Capsule, pos + Vector3.up * 0.8f * size, V(0.6f, 0.8f, 0.45f) * size, look.fans[Random.Range(0, look.fans.Length)], p);
        Deco(PrimitiveType.Sphere, pos + Vector3.up * 1.8f * size, Vector3.one * 0.42f * size, Color.Lerp(C(0.25f, 0.15f, 0.09f), C(0.9f, 0.7f, 0.55f), Random.value), p);
        crowd.Add((p, pos.y));
    }

    // Rangée d'immeubles ; le milieu peut rester libre pour le monument.
    void Skyline(float z, float minH, float maxH, float gap, Color[] colors, Color window)
    {
        for (float x = -120; x <= 120; x += 11)
        {
            if (Mathf.Abs(x) < gap) continue;
            float h = Random.Range(minH, maxH);
            Box(x, h / 2, z, 9, h, 8, colors[Random.Range(0, colors.Length)]);
            for (float y = 2; y < h - 1; y += 3)
                for (float dx = -3; dx <= 3; dx += 3)
                {
                    var w = Box(x + dx, y, z - 4.1f, 1.4f, 1.6f, 0.1f, window);
                    if (look.sunPower < 0.6f) Glow(w);
                }
        }
    }

    void Banner(float x, params Color[] stripes)
    {
        for (int i = 0; i < stripes.Length; i++) Box(x, 5 - i * 0.6f, match.config.width / 2 + 6, 6, 0.6f, 0.1f, stripes[i]);
        foreach (int s in new[] { -3, 3 }) Box(x + s, 2.6f, match.config.width / 2 + 6, 0.2f, 5.4f, 0.2f, Color.gray);
    }

    void Palm(float x, float z)
    {
        var top = V(x + 0.8f, 8, z);
        Beam(V(x, 0, z), top, 0.5f, C(0.5f, 0.36f, 0.22f));
        for (int i = 0; i < 7; i++)
        {
            var dir = Quaternion.Euler(0, i * 51.4f, 0) * Vector3.right;
            Beam(top, top + dir * 3 + Vector3.down, 0.35f, C(0.12f, 0.55f, 0.25f));
        }
    }

    void Rio()
    {
        var green = C(0.16f, 0.45f, 0.25f);
        Ball(V(75, 0, 220), V(45, 90, 45), C(0.42f, 0.38f, 0.33f));              // Pain de Sucre
        Ball(V(30, 0, 215), V(55, 40, 40), green);
        Ball(V(-55, 0, 230), V(90, 60, 60), green);                             // Corcovado
        Box(-55, 37, 225, 1.6f, 13, 1.6f, Color.white);                         // Christ Rédempteur
        Box(-55, 40, 225, 11, 1.3f, 1.3f, Color.white);
        Ball(V(-55, 45, 225), Vector3.one * 2.4f, Color.white);
        Color[] favela = { C(0.95f, 0.5f, 0.2f), C(0.2f, 0.65f, 0.8f), C(0.95f, 0.8f, 0.25f), C(0.85f, 0.3f, 0.45f) };
        for (int i = 0; i < 90; i++)
        {
            float x = Random.Range(-75f, 75f), row = Random.Range(0, 4);
            Box(x, 1.5f + row * 2, 28 + row * 4, 4, 3, 4, favela[Random.Range(0, 4)]);
        }
        Banner(-12, C(0f, 0.6f, 0.25f), C(1f, 0.85f, 0f), C(0.05f, 0.2f, 0.6f));
        Palm(-27, 16); Palm(27, 16);
    }

    void BuenosAires()
    {
        Box(0, 14, 80, 4, 28, 4, C(0.93f, 0.92f, 0.88f));                       // Obélisque
        var tip = Box(0, 28, 80, 2.8f, 2.8f, 2.8f, C(0.93f, 0.92f, 0.88f));
        tip.transform.rotation = Quaternion.Euler(45, 0, 45);
        Color[] boca = { C(0.9f, 0.2f, 0.15f), C(0.1f, 0.4f, 0.8f), C(0.98f, 0.78f, 0.1f), C(0.15f, 0.6f, 0.35f) };
        Skyline(30, 6, 11, 8, boca, C(0.95f, 0.95f, 0.9f));                     // La Boca
        var sky = C(0.46f, 0.67f, 0.86f);
        Banner(-12, sky, Color.white, sky); Banner(12, sky, Color.white, sky);
    }

    void Miami()
    {
        Color[] deco = { C(1f, 0.7f, 0.75f), C(0.6f, 0.9f, 0.85f), C(1f, 0.92f, 0.65f), C(0.8f, 0.75f, 0.95f) };
        Skyline(48, 7, 15, 0, deco, C(0.3f, 0.6f, 0.75f));                      // Art déco
        Box(0, -0.55f, 250, 800, 0.1f, 300, C(0.15f, 0.55f, 0.7f));             // océan
        for (float x = -42; x <= 42; x += 7) Palm(x, 22 + Mathf.Abs(x % 2) * 3);
        var disc = Ball(V(-50, 22, 300), Vector3.one * 34, C(1f, 0.5f, 0.3f));
        Glow(disc);
    }

    void NewYork()
    {
        Color[] stone = { C(0.35f, 0.38f, 0.45f), C(0.55f, 0.4f, 0.33f), C(0.6f, 0.62f, 0.65f) };
        Skyline(150, 18, 45, 8, stone, C(0.85f, 0.85f, 0.7f));
        Box(0, 26, 155, 10, 52, 8, stone[2]); Box(0, 55, 155, 5, 8, 5, stone[2]); // grand gratte-ciel
        Beam(V(0, 59, 155), V(0, 70, 155), 0.6f, Color.gray);
        var brick = C(0.62f, 0.45f, 0.35f);
        foreach (int s in new[] { -1, 1 })                                      // pont suspendu
        {
            Box(s * 22, 11, 60, 5, 22, 3, brick);
            for (float x = 0; x < 22; x += 2)
                Beam(V(s * (22 - x), 22 - x * 0.7f, 60), V(s * (22 - x - 2), 22 - (x + 2) * 0.7f, 60), 0.3f, Color.black);
            Beam(V(s * 22, 22, 60), V(s * 55, 6, 60), 0.3f, Color.black);
        }
        Box(0, 6, 60, 120, 1, 4, C(0.2f, 0.2f, 0.22f));
    }

    void Paris()
    {
        var iron = C(0.36f, 0.27f, 0.2f);
        float z = 190;
        foreach (int sx in new[] { -1, 1 })
            foreach (int sz in new[] { -1, 1 })                                 // tour Eiffel
            {
                Beam(V(sx * 12, 0, z + sz * 12), V(sx * 6, 12, z + sz * 6), 2, iron);
                Beam(V(sx * 6, 12, z + sz * 6), V(sx * 2.5f, 24, z + sz * 2.5f), 1.4f, iron);
                Beam(V(sx * 2.5f, 24, z + sz * 2.5f), V(sx * 0.5f, 42, z + sz * 0.5f), 0.8f, iron);
            }
        Box(0, 12, z, 15, 1.2f, 15, iron); Box(0, 24, z, 7, 1, 7, iron);
        Beam(V(0, 42, z), V(0, 49, z), 0.5f, iron);
        var cream = C(0.9f, 0.85f, 0.72f);
        Skyline(45, 8, 9, 14, new[] { cream }, C(0.25f, 0.3f, 0.4f));           // Haussmann
        for (float x = -120; x <= 120; x += 11)
            if (Mathf.Abs(x) >= 14) Box(x, 9.6f, 45, 9.4f, 1.6f, 8.4f, C(0.38f, 0.43f, 0.5f));
        Banner(-12, C(0.1f, 0.2f, 0.55f), Color.white, C(0.85f, 0.15f, 0.2f));
    }

    void Tokyo()
    {
        Color[] dark = { C(0.1f, 0.1f, 0.18f), C(0.16f, 0.12f, 0.24f) };
        Skyline(55, 12, 28, 8, dark, C(1f, 0.85f, 0.5f));
        Color[] neon = { C(1f, 0.2f, 0.65f), C(0.15f, 0.85f, 1f), C(0.4f, 1f, 0.45f) };
        for (int i = 0; i < 22; i++)
        {
            float x = (i % 2 == 0 ? -1 : 1) * Random.Range(12f, 60f);
            Glow(Box(x, Random.Range(4f, 16f), 50, 1.2f, Random.Range(3f, 7f), 0.2f, neon[i % 3]));
        }
        var red = C(1f, 0.3f, 0.15f);                                           // tour de Tokyo
        foreach (int s in new[] { -1, 1 }) Beam(V(s * 9, 0, 140), V(s * 1, 30, 140), 1.2f, red);
        for (int y = 6; y <= 24; y += 6) Glow(Box(0, y, 140, 16 - y * 0.5f, 0.7f, 0.7f, y % 12 == 0 ? Color.white : red));
        Beam(V(0, 30, 140), V(0, 41, 140), 0.6f, red);
    }

    void Istanbul()
    {
        var stone = C(0.82f, 0.75f, 0.66f);
        var lead = C(0.38f, 0.45f, 0.52f);
        Box(0, 6, 110, 30, 12, 16, stone);                                      // grande mosquée
        Ball(V(0, 12, 110), V(20, 18, 14), lead);
        Beam(V(0, 21, 110), V(0, 25, 110), 0.3f, C(0.9f, 0.7f, 0.2f));
        foreach (int s in new[] { -1, 1 })
        {
            Ball(V(s * 11, 12, 106), V(8, 7, 7), lead);
            foreach (float x in new[] { 19f, 27f })
            {
                Beam(V(s * x, 0, 108), V(s * x, 27, 108), 1.4f, stone);
                Beam(V(s * x, 27, 108), V(s * x, 33, 108), 0.7f, lead);
                Box(s * x, 20, 108, 2.4f, 0.6f, 2.4f, stone);
            }
        }
        Color[] houses = { C(0.75f, 0.4f, 0.3f), C(0.85f, 0.65f, 0.4f), stone };
        Skyline(40, 3, 7, 14, houses, C(0.25f, 0.2f, 0.2f));
    }

    void Update()
    {
        if (match.TotalGoals != goals) { goals = match.TotalGoals; if (goals > 0) cheerUntil = Time.time + 3f; }
        for (int i = 0; i < crowd.Count; i++)
        {
            var pos = crowd[i].t.position;
            pos.y = crowd[i].y + (Time.time < cheerUntil ? Mathf.Abs(Mathf.Sin(Time.time * 9 + i)) * 0.5f : 0);
            crowd[i].t.position = pos;
        }
    }
}
