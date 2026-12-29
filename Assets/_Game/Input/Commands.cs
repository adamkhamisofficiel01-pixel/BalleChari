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
    // 1re manette pour le joueur 1, 2e pour le joueur 2.
    Gamepad Pad() => Gamepad.all.Count > (second ? 1 : 0) ? Gamepad.all[second ? 1 : 0] : null;

    public void Clear() => latch = default;

    public void Poll()
    {
        var pad = Pad();
        if (pad != null)
        {
            latch.pass |= pad.buttonSouth.wasPressedThisFrame;
            latch.shoot |= pad.buttonWest.wasPressedThisFrame;
            latch.tackle |= pad.buttonEast.wasPressedThisFrame;
            latch.nutmeg |= pad.buttonNorth.wasPressedThisFrame;
            latch.change |= pad.leftShoulder.wasPressedThisFrame;
            latch.skill |= pad.rightShoulder.wasPressedThisFrame;
            latch.special |= pad.rightTrigger.wasPressedThisFrame;
        }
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
        var pad = Pad();
        if (pad != null) { var stick = pad.leftStick.ReadValue(); x += stick.x; z += stick.y; }
        c.move = Vector3.ClampMagnitude(new Vector3(x, 0, z), 1f);
        return c;
    }
}
