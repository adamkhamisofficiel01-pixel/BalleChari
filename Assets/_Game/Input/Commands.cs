using UnityEngine;
using UnityEngine.InputSystem;

public struct PlayerCommand { public Vector3 move; public bool pass, shoot, tackle, change; }

// Plus tard : manette, IA avancée ou réseau implémentent la même interface.
public interface ICommandSource { PlayerCommand Read(); }

public class KeyboardInput : ICommandSource
{
    bool pass, shoot, tackle, change;

    public void Clear() => pass = shoot = tackle = change = false;

    public void Poll()   // à appeler dans Update pour ne rater aucun appui
    {
        var k = Keyboard.current;
        if (k == null) return;
        pass |= k.eKey.wasPressedThisFrame;
        shoot |= k.spaceKey.wasPressedThisFrame;
        tackle |= k.fKey.wasPressedThisFrame;
        change |= k.leftShiftKey.wasPressedThisFrame;
    }

    public PlayerCommand Read()
    {
        var k = Keyboard.current;
        var c = new PlayerCommand { pass = pass, shoot = shoot, tackle = tackle, change = change };
        Clear();
        if (k == null) return c;
        float x = (k.dKey.isPressed || k.rightArrowKey.isPressed ? 1 : 0) - (k.aKey.isPressed || k.leftArrowKey.isPressed ? 1 : 0);
        float z = (k.wKey.isPressed || k.upArrowKey.isPressed ? 1 : 0) - (k.sKey.isPressed || k.downArrowKey.isPressed ? 1 : 0);
        c.move = new Vector3(x, 0, z).normalized;
        return c;
    }
}
