using UnityEngine;

public static class Widgets
{
    public static GUIStyle Title() => new GUIStyle(GUI.skin.label) { fontSize = 28, alignment = TextAnchor.MiddleCenter };
    public static int Wrap(int v, int n) => (v % n + n) % n;

    // Voile sombre pour la lisibilité sur les décors.
    public static void Veil(Rect r)
    {
        var old = GUI.color;
        GUI.color = new Color(0.02f, 0.03f, 0.06f, 0.72f);
        GUI.DrawTexture(r, Texture2D.whiteTexture);
        GUI.color = old;
    }

    public static bool Button(float y, string text) => GUI.Button(new Rect(Screen.width / 2f - 140, y, 280, 38), text);

    public static int Cycle(float y, string label, string value)
    {
        float x = Screen.width / 2f - 260;
        GUI.Box(new Rect(x, y, 520, 30), "");
        GUI.Label(new Rect(x + 10, y + 5, 150, 24), label);
        GUI.Label(new Rect(x + 210, y + 5, 260, 24), value);
        if (GUI.Button(new Rect(x + 165, y + 3, 36, 24), "<")) return -1;
        return GUI.Button(new Rect(x + 475, y + 3, 36, 24), ">") ? 1 : 0;
    }

    // Réglages rapides, réutilisés par le menu et la pause.
    public static void QuickAudio(float y, MatchManager m)
    {
        var s = m.settings;
        float x = Screen.width / 2f - 150;
        GUI.Box(new Rect(x - 10, y - 6, 320, 122), "");
        bool on = GUI.Toggle(new Rect(x, y, 200, 22), s.musicOn, " Musique activée");
        string[] names = { "Musique", "Effets", "Commentaire" };
        float[] v = { s.music, s.effects, s.voice };
        for (int i = 0; i < 3; i++)
        {
            GUI.Label(new Rect(x, y + 28 + i * 27, 100, 22), names[i]);
            v[i] = GUI.HorizontalSlider(new Rect(x + 110, y + 34 + i * 27, 180, 20), v[i], 0, 1);
        }
        if (on == s.musicOn && v[0] == s.music && v[1] == s.effects && v[2] == s.voice) return;
        s.musicOn = on; s.music = v[0]; s.effects = v[1]; s.voice = v[2];
        m.ApplySettings();
    }
}
