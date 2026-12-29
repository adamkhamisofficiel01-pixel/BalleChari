using System.Collections.Generic;
using UnityEngine;

// Terrain Tappi (Djambal Ngato) : ciel couvert, bruine, code au sol et mur tagué.
public class TappiArena : MonoBehaviour
{
    MatchManager match;
    readonly List<(Transform t, float y)> crowd = new List<(Transform, float)>();
    readonly List<(Material mat, Color dry, float gloss)> wet = new List<(Material, Color, float)>();
    readonly Transform[] drops = new Transform[350];
    int goals; float cheerUntil;

    public static GameObject Build(MatchManager m)
    {
        var a = new GameObject("TappiArena").AddComponent<TappiArena>();
        a.Init(m);
        return a.gameObject;
    }

    static Color C(float r, float g, float b) => new Color(r, g, b);

    GameObject Deco(PrimitiveType type, Vector3 pos, Vector3 scale, Color color, Transform parent = null)
    {
        var go = Factory.Shape(type, "Decor", pos, scale, color);
        Destroy(go.GetComponent<Collider>());
        go.transform.SetParent(parent != null ? parent : transform, true);
        return go;
    }

    void Picture(string name, Vector3 pos, Vector2 size, Quaternion rot)
    {
        var q = Deco(PrimitiveType.Quad, pos, new Vector3(size.x, size.y, 1), Color.white);
        q.transform.rotation = rot;
        var tex = Resources.Load<Texture2D>("Tappi/" + name);
        tex.anisoLevel = 8; tex.wrapMode = TextureWrapMode.Clamp;
        q.GetComponent<Renderer>().material = new Material(Shader.Find("Sprites/Default")) { mainTexture = tex };
    }

    void Init(MatchManager m)
    {
        match = m; goals = m.TotalGoals;
        float L = m.config.length, W = m.config.width, G = m.config.goalWidth;
        float back = W / 2 + 0.25f;

        foreach (var r in FindObjectsByType<Renderer>())
        {
            if (r.name == "Sol") { Remember(r.material); r.material.color = C(0.66f, 0.67f, 0.68f); r.material.SetFloat("_Smoothness", 0.75f); }
            if (r.name != "Mur") continue;
            r.material.color = C(0.36f, 0.4f, 0.45f);
            if (r.transform.localScale.y > 2) r.enabled = false;
        }
        // Les maillots : couleur sèche mémorisée.
        foreach (var p in m.players) Remember(p.GetComponent<Renderer>().material);

        Deco(PrimitiveType.Cube, new Vector3(0, -1.1f, 0), new Vector3(2000, 1, 2000), C(0.33f, 0.34f, 0.36f));
        Picture("code", new Vector3(0, 0.03f, 0), new Vector2(20, 13.1f), Quaternion.Euler(90, 0, 0));

        foreach (int s in new[] { -1, 1 })
        {
            Line(s * L / 2, 0, 0.15f, W);
            Line(0, s * (W / 2 - 0.4f), L, 0.15f);
            Line(s * (L / 2 - 6), 0, 0.15f, 12);
            foreach (int z in new[] { -6, 6 }) Line(s * (L / 2 - 3), z, 6, 0.15f);
            float x = s * L / 2;
            foreach (int z in new[] { -1, 1 })
                Deco(PrimitiveType.Cube, new Vector3(x, 1.2f, z * G / 2), new Vector3(0.25f, 2.4f, 0.25f), Color.white);
            Deco(PrimitiveType.Cube, new Vector3(x, 2.4f, 0), new Vector3(0.25f, 0.25f, G), Color.white);
            for (float z = -G / 2; z <= G / 2; z += 0.5f)
                Deco(PrimitiveType.Cube, new Vector3(x + s * 2, 1.2f, z), new Vector3(0.03f, 2.4f, 0.03f), Color.white);
        }

        // Grands murs tagués couvrant tout l'arrière des deux buts, avec retour aux angles du fond
        float depth = back + 6;
        foreach (int s in new[] { -1, 1 })
        {
            float x = s * (L / 2 + 8);
            Deco(PrimitiveType.Cube, new Vector3(x + s * 0.4f, 4, 0), new Vector3(0.6f, 8.2f, depth * 2), C(0.45f, 0.4f, 0.34f));
            Picture("mur", new Vector3(x, 4, 0), new Vector2(depth * 2, 8), Quaternion.Euler(0, s * 90, 0));
            Deco(PrimitiveType.Cube, new Vector3(s * (L / 2 + 5), 4, depth + 0.4f), new Vector3(6, 8.2f, 0.6f), C(0.55f, 0.48f, 0.38f));
        }

        // Mur du fond
        Deco(PrimitiveType.Cube, new Vector3(0, 1.6f, depth), new Vector3(L + 4, 3.2f, 0.6f), C(0.55f, 0.52f, 0.5f));

        // Grands bâtiments
        for (int i = 0; i < 16; i++)
        {
            float x = -105 + i * 14 + Random.Range(-2f, 2f), h = Random.Range(16f, 34f), z = Random.Range(45f, 75f);
            Deco(PrimitiveType.Cube, new Vector3(x, h / 2, z + 5.1f), new Vector3(11, h, 10), C(0.45f, 0.47f, 0.5f));
            Picture("facade", new Vector3(x, h / 2, z), new Vector2(11, h), Quaternion.identity);
        }

        // Public : vestes et tenues variées
        for (int i = 0; i < 70; i++) Person(new Vector3(Random.Range(-L / 2, L / 2), 0, back + Random.Range(1f, 4.5f)), 1f, i % 3 != 0);
        for (int i = 0; i < 30; i++) Person(new Vector3(Random.Range(-L / 2, L / 2), 0, -back - Random.Range(1.2f, 3f)), 0.85f, i % 3 != 0);
        for (int i = 0; i < 24; i++) Person(new Vector3(L / 2 + Random.Range(3.5f, 6.5f), 0, Random.Range(-W / 2, W / 2)), 1f, i % 3 != 0);

        for (int i = 0; i < drops.Length; i++)
            drops[i] = Deco(PrimitiveType.Cube, new Vector3(Random.Range(-35f, 35f), Random.Range(0f, 20f), Random.Range(-25f, 30f)),
                new Vector3(0.025f, 0.35f, 0.025f), C(0.75f, 0.82f, 0.95f)).transform;

        var sun = FindAnyObjectByType<Light>();
        if (sun != null)
        {
            sun.transform.rotation = Quaternion.Euler(55, -25, 0);
            sun.color = C(0.82f, 0.87f, 0.95f); sun.intensity = 0.8f; sun.shadows = LightShadows.Soft;
        }
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = C(0.55f, 0.58f, 0.65f);
        var cam = Camera.main != null ? Camera.main : FindAnyObjectByType<Camera>();
        cam.gameObject.AddComponent<CameraRig>().match = m;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = C(0.52f, 0.56f, 0.62f);
        cam.farClipPlane = 3000;
    }

    void Line(float x, float z, float sx, float sz) =>
        Deco(PrimitiveType.Cube, new Vector3(x, 0.01f, z), new Vector3(sx, 0.02f, sz), Color.white);

    void Person(Vector3 pos, float size, bool jacket)
    {
        size *= Random.Range(0.9f, 1.1f);
        var p = new GameObject("Supporter").transform;
        p.SetParent(transform);
        p.position = pos;
        Color top = jacket ? Random.ColorHSV(0, 1, 0.35f, 0.7f, 0.2f, 0.6f) : Random.ColorHSV(0, 1, 0.4f, 0.9f, 0.6f, 0.95f);
        Color skin = Color.Lerp(C(0.25f, 0.15f, 0.09f), C(0.5f, 0.33f, 0.22f), Random.value);
        foreach (float x in new[] { -0.14f, 0.14f })
            Deco(PrimitiveType.Capsule, pos + new Vector3(x, 0.4f, 0) * size, new Vector3(0.22f, 0.4f, 0.22f) * size, C(0.1f, 0.12f, 0.2f), p);
        Deco(PrimitiveType.Capsule, pos + Vector3.up * 1.05f * size, new Vector3(0.55f, 0.42f, 0.4f) * size, top, p);
        foreach (float x in new[] { -0.36f, 0.36f })
            Deco(PrimitiveType.Capsule, pos + new Vector3(x, 1.05f, 0) * size, new Vector3(0.16f, 0.34f, 0.16f) * size, top, p);
        if (jacket) // fermeture éclair
            Deco(PrimitiveType.Cube, pos + new Vector3(0, 1.05f, -0.21f) * size, new Vector3(0.04f, 0.6f, 0.02f) * size, Color.white, p);
        Deco(PrimitiveType.Sphere, pos + Vector3.up * 1.68f * size, Vector3.one * 0.4f * size, skin, p);
        crowd.Add((p, pos.y));
    }

    void Remember(Material mat) => wet.Add((mat, mat.color, mat.GetFloat("_Smoothness")));

    void Update()
    {
        if (match.TotalGoals != goals) { goals = match.TotalGoals; if (goals > 0) cheerUntil = Time.time + 3f; }
        for (int i = 0; i < crowd.Count; i++)
        {
            var pos = crowd[i].t.position;
            pos.y = crowd[i].y + (Time.time < cheerUntil ? Mathf.Abs(Mathf.Sin(Time.time * 9 + i)) * 0.5f : 0);
            crowd[i].t.position = pos;
        }
        foreach (var d in drops)
        {
            d.position += Vector3.down * 14 * Time.deltaTime;
            if (d.position.y < 0) d.position += Vector3.up * 20;
        }
        // Le premier élément est le sol (déjà mouillé) ; les suivants sont les maillots.
        float soak = Mathf.Clamp01((match.Elapsed - match.config.wetAfter) / 30f);
        for (int i = 1; i < wet.Count; i++)
        {
            wet[i].mat.color = wet[i].dry * Mathf.Lerp(1f, 0.55f, soak);
            wet[i].mat.SetFloat("_Smoothness", Mathf.Lerp(wet[i].gloss, 0.9f, soak));
        }
    }

    // En quittant Tappi, le sol et les maillots redeviennent secs.
    void OnDestroy()
    {
        foreach (var w in wet)
            if (w.mat != null) { w.mat.color = w.dry; w.mat.SetFloat("_Smoothness", w.gloss); }
    }
}
