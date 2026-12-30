using UnityEngine;

// Schéma de manette et réaffectation par capture d'appui.
public class PadView
{
    readonly MatchManager m;
    int action;
    bool capturing, armed;
    static string Name(int i) => new[] { "Passe / Pressing", "Tir", "Centre", "Sprint", "Tacle debout", "Tacle glissé",
        "Saut / Tête", "Petit pont", "Feinte", "Tir spécial", "Changer de joueur", "Caméra", "Pause" }[i];
    public PadView(MatchManager match) => m = match;

    public void Draw(float y)
    {
        var s = m.settings;
        if (s.bindings == null || s.bindings.Length != 13) s.bindings = PadReader.Defaults();
        var d = PadReader.Get(0, s.device);
        int step = m.focus.Cycle(y, "Action", Name(action) + " : " + PadReader.Label(s.bindings[action]));
        action = Widgets.Wrap(action + step, 13);
        if (m.focus.Button(y + 34, capturing ? "Appuyez sur un bouton..." : "Réaffecter")) { capturing = true; armed = false; }
        Capture(d);

        // Position de chaque bouton, dans l'ordre de PadReader.Buttons().
        Vector2[] at = { new Vector2(150, 110), new Vector2(190, 82), new Vector2(110, 82), new Vector2(150, 54),
            new Vector2(-170, 28), new Vector2(150, 28), new Vector2(-170, 2), new Vector2(150, 2),
            new Vector2(-55, 50), new Vector2(25, 50), new Vector2(-150, 82), new Vector2(40, 100) };
        var names = PadReader.Buttons();
        float cx = Screen.width / 2f - 20, top = y + 76;
        for (int i = 0; i < names.Length; i++)
        {
            var old = GUI.color;
            if (PadReader.Control(d, names[i])?.isPressed == true) GUI.color = Color.green;
            else if (s.bindings[action] == names[i]) GUI.color = Color.yellow;
            GUI.Box(new Rect(cx + at[i].x, top + at[i].y, 42, 24), PadReader.Label(names[i]));
            GUI.color = old;
        }
    }

    void Capture(UnityEngine.InputSystem.InputDevice d)
    {
        if (!capturing) return;
        string held = null;
        foreach (var name in PadReader.Buttons())
            if (PadReader.Control(d, name)?.isPressed == true) held = name;
        if (held == null) { armed = true; return; }   // on attend d'abord que tout soit relâché
        if (!armed) return;
        var map = m.settings.bindings;
        // Attaque : passe, tir, centre, gestes. Défense : tacles, saut. Échange en cas de doublon.
        bool Defensive(int i) => i >= 4 && i <= 6;
        for (int i = 0; i < map.Length; i++)
            if (i != action && map[i] == held && Defensive(i) == Defensive(action)) map[i] = map[action];
        map[action] = held;
        capturing = false;
        m.ApplySettings();
    }

    public void Cancel() => capturing = false;
    public bool Capturing => capturing;
}
