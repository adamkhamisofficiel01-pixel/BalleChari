using UnityEngine;

// Configuration façon PES : choisir une action, appuyer sur un bouton, c'est enregistré.
public class PadView
{
    readonly MatchManager m;
    int action = -1;
    bool armed;
    readonly (PadButton id, string name)[] actions =
    {
        (PadButton.Pass, "Passe"), (PadButton.Shoot, "Tir"), (PadButton.Cross, "Centre"), (PadButton.Sprint, "Sprint"),
        (PadButton.Tackle, "Tacle debout"), (PadButton.Slide, "Tacle glissé"), (PadButton.Press, "Pressing"), (PadButton.Nutmeg, "Petit pont"),
        (PadButton.Skill, "Feinte"), (PadButton.Special, "Tir spécial"), (PadButton.Change, "Changer joueur"), (PadButton.View, "Caméra"),
    };
    public PadView(MatchManager match) => m = match;
    public bool Capturing => action >= 0;

    public void Draw(float y)
    {
        var s = m.settings;
        if (s.padMap == null || s.padMap.Length != 13) s.padMap = PadReader.Defaults();
        for (int i = 0; i < actions.Length; i++)
        {
            int id = (int)actions[i].id;
            var rect = new Rect(Screen.width / 2f - 260 + i % 2 * 265, y + i / 2 * 34, 250, 28);
            string value = action == id ? "appuyez..." : PadReader.Label(s.padMap[id]);
            if (m.focus.Button(rect, actions[i].name + " : " + value) && action < 0) { action = id; armed = false; }
        }
        Capture();
    }

    void Capture()
    {
        if (action < 0) return;
        var d = PadReader.Get(0, m.settings.device);
        if (d == null) { action = -1; return; }
        string held = null;
        foreach (var name in PadReader.Buttons())
            if (PadReader.Control(d, name)?.isPressed == true) held = name;
        if (held == null) { armed = true; return; }   // attendre que tout soit relâché
        if (!armed) return;
        // Échange en cas de doublon, à l'intérieur de l'attaque ou de la défense.
        bool Defensive(int i) => i >= 4 && i <= 6;
        var map = m.settings.padMap;
        for (int i = 0; i < map.Length; i++)
            if (i != action && map[i] == held && Defensive(i) == Defensive(action)) map[i] = map[action];
        map[action] = held;
        action = -1;
        m.ApplySettings();
    }
}
