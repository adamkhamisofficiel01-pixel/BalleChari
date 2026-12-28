using UnityEngine;
using UnityEngine.InputSystem;

public struct PlayerCommand { public Vector3 move; public bool pass, shoot, tackle, change, skill, nutmeg, special; }

// Manette, IA avancée ou réseau pourront implémenter la même interface.
public interface ICommandSource { PlayerCommand Read(); }

public class KeyboardInput : ICommandSource
{
    public bool shared;              // true : clavier partagé à deux
    readonly bool second;
    PlayerCommand latch;

    public KeyboardInput(bool second = false) => this.second = second;
    public void Clear() => latch = default;

    public void Poll()
    {
        var k = Keyboard.current;
        if (k == null) return;
        latch.pass |= (second ? k.kKey : k.eKey).wasPressedThisFrame;
        latch.shoot |= (second ? k.lKey : k.spaceKey).wasPressedThisFrame;
        latch.tackle |= (second ? k.jKey : k.fKey).wasPressedThisFrame;
        latch.change |= (second ? k.rightShiftKey : k.leftShiftKey).wasPressedThisFrame;
        latch.skill |= (second ? k.iKey : k.rKey).wasPressedThisFrame;
        latch.nutmeg |= (second ? k.oKey : k.tKey).wasPressedThisFrame;
        latch.special |= (second ? k.pKey : k.gKey).wasPressedThisFrame;
    }

    public PlayerCommand Read()
    {
        var c = latch;
        Clear();
        var k = Keyboard.current;
        if (k == null) return c;
        float x = 0, z = 0;
        if (!second)
        {
            x = (k.dKey.isPressed ? 1 : 0) - (k.aKey.isPressed ? 1 : 0);
            z = (k.wKey.isPressed ? 1 : 0) - (k.sKey.isPressed ? 1 : 0);
        }
        if (second || !shared)
        {
            x += (k.rightArrowKey.isPressed ? 1 : 0) - (k.leftArrowKey.isPressed ? 1 : 0);
            z += (k.upArrowKey.isPressed ? 1 : 0) - (k.downArrowKey.isPressed ? 1 : 0);
        }
        c.move = new Vector3(x, 0, z).normalized;
        return c;
    }
}
