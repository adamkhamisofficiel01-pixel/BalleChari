using System.Collections.Generic;
using UnityEngine;

// Terrain Bololo (N'Djamena, 17 h) : Place de la Nation, voitures et public.
public class BololoArena : MonoBehaviour
{
    MatchManager match;
    readonly List<(Transform t, float y)> crowd = new List<(Transform, float)>();
    int goals, people; float cheerUntil;

    public static GameObject Build(MatchManager m)
    {
        var a = new GameObject("BololoArena").AddComponent<BololoArena>();
        a.Init(m);
        return a.gameObject;
    }

    static Color C(float r, float g, float b) => new Color(r, g, b);
    static readonly Color Steel = C(0.78f, 0.8f, 0.83f), Bronze = C(0.36f, 0.17f, 0.1f),
        Gold = C(0.9f, 0.68f, 0.2f), Dark = C(0.08f, 0.08f, 0.09f);

    GameObject Deco(PrimitiveType type, Vector3 pos, Vector3 scale, Color color, Transform parent = null)
    {
        var go = Factory.Shape(type, "Decor", pos, scale, color);
        Destroy(go.GetComponent<Collider>());
        go.transform.SetParent(parent != null ? parent : transform, true);
        return go;
    }

    // Cylindre tendu entre deux points.
    void Beam(Vector3 a, Vector3 b, float width, Color color, Transform parent = null)
    {
        var go = Deco(PrimitiveType.Cylinder, (a + b) / 2, new Vector3(width, (b - a).magnitude / 2, width), color, parent);
        go.transform.rotation = Quaternion.FromToRotation(Vector3.up, b - a);
    }

    void Init(MatchManager m)
    {
        match = m;
        goals = m.TotalGoals;
        float L = m.config.length, W = m.config.width, G = m.config.goalWidth;
        foreach (var r in FindObjectsByType<Renderer>())
        {
            if (r.name == "Sol") r.material.color = C(0.6f, 0.58f, 0.55f);
            if (r.name != "Mur") continue;
            r.material.color = C(0.75f, 0.66f, 0.52f);
            if (r.transform.localScale.y > 2) r.enabled = false;
        }
        Deco(PrimitiveType.Cube, new Vector3(0, -1.1f, 0), new Vector3(2000, 1, 2000), C(0.42f, 0.38f, 0.34f));

        // Lignes
        foreach (int s in new[] { -1, 0, 1 }) Line(s * L / 2, 0, 0.15f, W);
        foreach (int s in new[] { -1, 1 })
        {
            Line(0, s * (W / 2 - 0.4f), L, 0.15f);
            Line(s * (L / 2 - 6), 0, 0.15f, 12);
            foreach (int z in new[] { -6, 6 }) Line(s * (L / 2 - 3), z, 6, 0.15f);
        }
        for (int i = 0; i < 40; i++)
            Line(Mathf.Cos(i * Mathf.PI / 20) * 4, Mathf.Sin(i * Mathf.PI / 20) * 4, 0.3f, 0.3f);

        // Buts
        foreach (int s in new[] { -1, 1 })
        {
            float x = s * L / 2;
            foreach (int z in new[] { -1, 1 }) Beam(new Vector3(x, 0, z * G / 2), new Vector3(x, 2.4f, z * G / 2), 0.25f, Color.white);
            Beam(new Vector3(x, 2.4f, -G / 2), new Vector3(x, 2.4f, G / 2), 0.25f, Color.white);
            for (float z = -G / 2; z <= G / 2; z += 0.6f)
                Beam(new Vector3(x, 2.4f, z), new Vector3(x + s * 2.5f, 0, z), 0.04f, C(0.85f, 0.85f, 0.8f));
        }

        // Grillage
        Color fence = C(0.25f, 0.26f, 0.28f);
        float back = W / 2 + 0.25f, end = L / 2 + 0.25f;
        for (float x = -L / 2; x <= L / 2; x += 1.2f) Beam(new Vector3(x, 1, back), new Vector3(x, 2.4f, back), 0.05f, fence);
        Beam(new Vector3(-end, 2.4f, back), new Vector3(end, 2.4f, back), 0.07f, fence);
        Beam(new Vector3(-end, 1.4f, -back), new Vector3(end, 1.4f, -back), 0.07f, fence);
        foreach (int s in new[] { -1, 1 })
            for (float z = -back; z <= back; z += 1.2f)
                if (Mathf.Abs(z) > G / 2) Beam(new Vector3(s * end, 1, z), new Vector3(s * end, 2.2f, z), 0.05f, fence);

        // 5 voitures : 2 à gauche, 2 à droite, 1 au fond
        Car(new Vector3(-L / 2 - 6, 0, -6), 90, Color.white, false);
        Car(new Vector3(-L / 2 - 6, 0, 6), 90, C(0.72f, 0.62f, 0.43f), true);
        Car(new Vector3(L / 2 + 6, 0, -6), 90, C(0.55f, 0.53f, 0.52f), false);
        Car(new Vector3(L / 2 + 6, 0, 6), 90, C(0.18f, 0.18f, 0.2f), false);
        Car(new Vector3(-11, 0, back + 4), 0, Color.white, false);

        // Public debout sans voiture
        for (int i = 0; i < 40; i++)
            Person(new Vector3(Random.Range(-L / 2, L / 2), 0, back + Random.Range(1f, 2.5f)), 0);
        for (int i = 0; i < 24; i++)
            Person(new Vector3(Random.Range(-L / 2, L / 2), 0, -back - Random.Range(1.2f, 3f)), 0, 0.85f);

        Monument(new Vector3(0, 0, back + 34));

        // Maisons de chaque côté, sans cacher le monument
        for (int i = 0; i < 14; i++)
        {
            float x = (i < 7 ? -1 : 1) * (17 + i % 7 * 7.5f);
            float h = Random.Range(3f, 5f);
            var pos = new Vector3(x, h / 2, back + 17 + Random.Range(-2f, 3f));
            Deco(PrimitiveType.Cube, pos, new Vector3(6, h, 5), C(0.78f, 0.6f, 0.42f) * Random.Range(0.8f, 1.15f));
            Deco(PrimitiveType.Cube, new Vector3(x, 1, pos.z - 2.55f), new Vector3(1.2f, 2, 0.1f), C(0.2f, 0.35f, 0.45f));
        }

        // Grands bâtiments flous au loin
        var blur = new Texture2D(8, 16) { wrapMode = TextureWrapMode.Clamp };
        for (int x = 0; x < 8; x++)
            for (int y = 0; y < 16; y++)
                blur.SetPixel(x, y, x % 2 == 1 && y % 2 == 1 ? C(0.62f, 0.55f, 0.55f) : C(0.85f, 0.72f, 0.62f));
        blur.Apply();
        for (int i = 0; i < 22; i++)
        {
            float h = Random.Range(14f, 36f);
            var b = Deco(PrimitiveType.Cube, new Vector3(-210 + i * 20, h / 2, Random.Range(150f, 210f)), new Vector3(16, h, 10), Color.white);
            b.GetComponent<Renderer>().material = new Material(Shader.Find("Sprites/Default")) { mainTexture = blur };
        }

        // Soleil de 17 h
        var sun = FindAnyObjectByType<Light>();
        if (sun != null)
        {
            sun.transform.rotation = Quaternion.Euler(22, -65, 0);
            sun.color = C(1f, 0.76f, 0.5f); sun.intensity = 1.15f; sun.shadows = LightShadows.Soft;
        }
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = C(0.55f, 0.46f, 0.42f);
        var cam = Camera.main != null ? Camera.main : FindAnyObjectByType<Camera>();
        cam.gameObject.AddComponent<CameraRig>().match = m;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = C(0.93f, 0.7f, 0.5f);
        cam.farClipPlane = 3000;
    }

    void Line(float x, float z, float sx, float sz) =>
        Deco(PrimitiveType.Cube, new Vector3(x, 0.01f, z), new Vector3(sx, 0.02f, sz), Color.white);

    // Arche double, statue à la chaîne brisée et drapeau.
    void Monument(Vector3 o)
    {
        Deco(PrimitiveType.Cylinder, o + Vector3.up * 0.3f, new Vector3(22, 0.3f, 8), C(0.7f, 0.65f, 0.58f));
        foreach (float dz in new[] { -0.9f, 0.9f })
            for (int i = 0; i < 24; i++)
            {
                float a = -1 + i / 12f, b = -1 + (i + 1) / 12f;
                System.Func<float, Vector3> P = t => o + new Vector3(t * 9, 20 * (1 - Mathf.Pow(Mathf.Abs(t), 2.2f)), dz * Mathf.Abs(t));
                Beam(P(a), P(b), 0.45f + 0.7f * Mathf.Abs(a + b) / 2, Steel);
            }
        Deco(PrimitiveType.Sphere, o + Vector3.up * 20.5f, Vector3.one * 1.3f, Gold);
        Beam(o + Vector3.up * 21, o + Vector3.up * 23.5f, 0.15f, Gold);

        Beam(o + Vector3.up * 0.5f, o + Vector3.up * 14, 0.2f, Steel);
        var flag = new[] { C(0f, 0.15f, 0.4f), C(1f, 0.8f, 0f), C(0.78f, 0.06f, 0.18f) };
        for (int i = 0; i < 3; i++)
            Deco(PrimitiveType.Cube, o + new Vector3(0.6f + i, 12.8f, 0), new Vector3(1, 2, 0.1f), flag[i]);

        Vector3 s = o + new Vector3(0, 0, -3);
        Deco(PrimitiveType.Sphere, s + Vector3.up * 1f, new Vector3(3.5f, 1.8f, 2.5f), Dark);
        Beam(s + new Vector3(-0.8f, 1.6f, 0), s + new Vector3(-0.2f, 4, 0), 0.5f, Bronze);
        Beam(s + new Vector3(0.8f, 1.6f, 0), s + new Vector3(0.2f, 4, 0), 0.5f, Bronze);
        Deco(PrimitiveType.Cylinder, s + Vector3.up * 3.8f, new Vector3(1.2f, 0.7f, 0.9f), Bronze);
        Beam(s + Vector3.up * 4, s + Vector3.up * 6, 0.85f, Bronze);
        Deco(PrimitiveType.Sphere, s + Vector3.up * 6.6f, Vector3.one * 0.8f, Bronze);
        foreach (int side in new[] { -1, 1 })
        {
            Vector3 hand = s + new Vector3(side * 1.9f, side < 0 ? 8.6f : 7.6f, 0);
            Beam(s + new Vector3(side * 0.4f, 5.7f, 0), hand, 0.28f, Bronze);
            Beam(hand, hand + new Vector3(-side * 0.3f, -1, 0), 0.08f, Dark);   // chaîne brisée
        }
    }

    void Car(Vector3 pos, float yaw, Color paint, bool pickup)
    {
        var root = new GameObject("Voiture").transform;
        root.SetParent(transform);
        root.position = pos;
        Box(root, 0, 0.95f, 4.8f, 0.8f, 2.2f, paint);
        float cab = pickup ? 0.2f : -0.5f, size = pickup ? 2f : 3f;
        Box(root, cab, 1.7f, size, 0.75f, 2.1f, Dark);        // vitres
        Box(root, cab, 2.15f, size + 0.1f, 0.18f, 2.15f, paint); // toit
        foreach (float x in new[] { -1.6f, 1.6f })
            foreach (float z in new[] { -1.1f, 1.1f })
                Beam(pos + new Vector3(x, 0.5f, z - 0.2f), pos + new Vector3(x, 0.5f, z + 0.2f), 1f, Dark, root);
        foreach (float z in new[] { -0.7f, 0.7f }) Box(root, 2.42f, 1.05f, 0.08f, 0.25f, 0.45f, C(1f, 0.95f, 0.75f), z);

        // Debout sur le toit, penchés par-dessus, et sortis à côté : personne à l'intérieur.
        Person(pos + new Vector3(cab - 0.7f, 2.2f, 0), 0);
        Person(pos + new Vector3(cab + 0.5f, 2.2f, 0.3f), 0);
        Person(pos + new Vector3(-1f, 0, -1.6f), 30);
        Person(pos + new Vector3(1.4f, 0, 1.6f), -30);
        root.rotation = Quaternion.Euler(0, yaw, 0);
        // Les personnes pivotent avec la voiture.
        for (int i = crowd.Count - 4; i < crowd.Count; i++)
        {
            crowd[i].t.RotateAround(pos, Vector3.up, yaw);
        }
    }

    void Box(Transform root, float x, float y, float sx, float sy, float sz, Color color, float z = 0) =>
        Deco(PrimitiveType.Cube, root.position + new Vector3(x, y, z), new Vector3(sx, sy, sz), color, root);

    // Une personne sur deux porte le boubou.
    void Person(Vector3 pos, float lean, float size = 1f)
    {
        var p = new GameObject("Supporter").transform;
        p.SetParent(transform);
        p.position = pos;
        Color skin = C(0.3f, 0.19f, 0.12f);
        Color cloth = Random.ColorHSV(0, 1, 0.4f, 0.8f, 0.4f, 0.9f);
        if (people++ % 2 == 0)
        {
            Color[] boubous = { Color.white, C(0.75f, 0.85f, 0.95f), C(0.2f, 0.3f, 0.6f), C(0.85f, 0.75f, 0.55f) };
            cloth = boubous[Random.Range(0, boubous.Length)];
            Deco(PrimitiveType.Capsule, pos + Vector3.up * 0.75f * size, new Vector3(0.85f, 0.75f, 0.6f) * size, cloth, p);
            Deco(PrimitiveType.Cylinder, pos + Vector3.up * 1.9f * size, new Vector3(0.42f, 0.1f, 0.42f) * size, Color.white, p);
        }
        else
        {
            foreach (float x in new[] { -0.15f, 0.15f })
                Deco(PrimitiveType.Cube, pos + new Vector3(x, 0.35f, 0) * size, new Vector3(0.22f, 0.7f, 0.25f) * size, Dark, p);
            Deco(PrimitiveType.Capsule, pos + Vector3.up * size, new Vector3(0.55f, 0.45f, 0.45f) * size, cloth, p);
        }
        Deco(PrimitiveType.Sphere, pos + Vector3.up * 1.65f * size, Vector3.one * 0.42f * size, skin, p);
        p.rotation = Quaternion.Euler(lean, 0, 0);
        crowd.Add((p, pos.y));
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
