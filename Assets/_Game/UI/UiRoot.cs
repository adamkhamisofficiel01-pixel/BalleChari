using UnityEngine;

// Aiguille vers la bonne vue et joue le son de clic.
public class UiRoot
{
    readonly MatchManager m;
    readonly MenuView menu;
    readonly HudView hud;
    public UiRoot(MatchManager match) { m = match; menu = new MenuView(match); hud = new HudView(match); }

    public void Draw()
    {
        bool released = Event.current.type == EventType.MouseUp;
        GUI.changed = false;
        m.focus.Begin();
        if (m.InMenu) menu.Draw(); else hud.Draw();
        m.focus.End();
        if (released && GUI.changed) m.Sound.Click();
    }
}
