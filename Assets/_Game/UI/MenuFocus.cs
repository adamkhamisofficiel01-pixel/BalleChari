using UnityEngine;

// Boutons utilisables à la souris et à la manette (croix/stick, A valider, B retour).
public class MenuFocus
{
    readonly MatchManager m;
    int focus, count, total, move, side;
    bool submit, held;
    object screen;
    float readyAt;
    public MenuFocus(MatchManager match) => m = match;

    public bool Locked;   // pendant une réaffectation
    public void Poll()
    {
        if (Locked) { readyAt = Time.unscaledTime + 0.4f; held = true; return; }
        object now = (m.InMenu, m.router.Current, m.Paused, m.Ended);
        if (!now.Equals(screen)) { screen = now; focus = 0; submit = false; move = side = 0; readyAt = Time.unscaledTime + 0.6f; }
        if (!(m.InMenu || m.Paused || m.Ended)) return;
        var d = PadReader.Get(0, m.settings.device);
        if (d == null) return;
        Vector2 v = PadReader.Stick(d, m.settings.deadLeft);
        if (d is UnityEngine.InputSystem.Gamepad g) v += g.dpad.ReadValue();
        bool pushed = v.magnitude > 0.5f;
        if (pushed && !held)
        {
            if (Mathf.Abs(v.y) > Mathf.Abs(v.x)) move = v.y > 0 ? -1 : 1; else side = v.x > 0 ? 1 : -1;
        }
        held = pushed;
        if (Time.unscaledTime < readyAt) return;
        if (PadReader.Control(d, "buttonSouth")?.wasPressedThisFrame == true) submit = true;
        if (m.InMenu && PadReader.Control(d, "buttonEast")?.wasPressedThisFrame == true) m.router.Back();
    }

    public void Begin() { count = 0; Locked = false; }

    public void End()
    {
        total = count;
        if (Event.current.type != EventType.Repaint) return;
        if (total > 0 && move != 0) focus = Widgets.Wrap(focus + move, total);
        move = side = 0; submit = false;
    }

    bool Focused(Rect r, out bool here)
    {
        here = count++ == focus && PadReader.Get(0, m.settings.device) != null;
        if (here) GUI.Box(new Rect(r.x - 4, r.y - 3, r.width + 8, r.height + 6), "");
        return here && Event.current.type == EventType.Repaint;
    }

    public bool Button(Rect r, string text)
    {
        bool pad = Focused(r, out bool here) && submit;
        bool clicked = GUI.Button(r, here ? "> " + text + " <" : text);
        if (pad) { submit = false; m.Sound.Click(); }
        return clicked || pad;
    }

    public bool Button(float y, string text) => Button(new Rect(Screen.width / 2f - 140, y, 280, 38), text);

    public int Cycle(float y, string label, string value)
    {
        float x = Screen.width / 2f - 260;
        var row = new Rect(x, y, 520, 30);
        GUI.Box(row, "");
        int pad = Focused(row, out _) ? (submit ? 1 : side) : 0;
        if (pad != 0) { side = 0; submit = false; m.Sound.Click(); }
        GUI.Label(new Rect(x + 10, y + 5, 150, 24), label);
        GUI.Label(new Rect(x + 210, y + 5, 260, 24), value);
        if (GUI.Button(new Rect(x + 165, y + 3, 36, 24), "<")) return -1;
        if (GUI.Button(new Rect(x + 475, y + 3, 36, 24), ">")) return 1;
        return pad;
    }
}
