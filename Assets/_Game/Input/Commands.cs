using UnityEngine;
using UnityEngine.InputSystem;

public struct PlayerCommand { public Vector3 move; public bool pass, shoot, tackle, change, skill, nutmeg, special, block; public float power; }

public interface ICommandSource { PlayerCommand Read(); }

public class KeyboardInput : ICommandSource
{
    const float Buffer = 0.18f, FullCharge = 0.8f;
    public bool shared;              // true : clavier partagé à deux
    readonly bool second;
    PlayerCommand latch;
    public GameSettingsData settings;
    bool triggerHeld;
    InputDevice Pad => PadReader.Get(Index, settings?.device ?? 0);
    float passStart = -1, shootStart = -1, passUntil, shootUntil, power;

    public KeyboardInput(bool second = false) => this.second = second;
    int Index => second ? 1 : 0;

    public void Clear() { latch = default; passStart = shootStart = -1; passUntil = shootUntil = 0; }
    public void Consume() => passUntil = shootUntil = 0;

    // Jauge en cours de charge (0 à 1).
    public float Charge
    {
        get
        {
            float start = Mathf.Max(passStart, shootStart);
            return start < 0 ? 0 : Mathf.Clamp01((Time.unscaledTime - start) / FullCharge);
        }
    }

    public void Poll()
    {
        var k = Keyboard.current;
        var d = Pad;
        var passPad = PadReader.Button(d, PadButton.Pass);
        var shootPad = PadReader.Button(d, PadButton.Shoot);
        var passKey = k == null ? null : second ? k.kKey : k.eKey;
        var shootKey = k == null ? null : second ? k.lKey : k.spaceKey;

        Track(passKey?.wasPressedThisFrame == true || passPad?.wasPressedThisFrame == true,
              passKey?.wasReleasedThisFrame == true || passPad?.wasReleasedThisFrame == true, ref passStart, ref passUntil);
        Track(shootKey?.wasPressedThisFrame == true || shootPad?.wasPressedThisFrame == true,
              shootKey?.wasReleasedThisFrame == true || shootPad?.wasReleasedThisFrame == true, ref shootStart, ref shootUntil);

        // Sans le ballon, le bouton de passe sert à bloquer dès l'appui.
        latch.block |= passKey?.wasPressedThisFrame == true || passPad?.wasPressedThisFrame == true;
        latch.tackle |= PadReader.Button(d, PadButton.Tackle)?.wasPressedThisFrame == true;
        latch.change |= PadReader.Button(d, PadButton.Change)?.wasPressedThisFrame == true;
        latch.skill |= PadReader.Button(d, PadButton.Skill)?.wasPressedThisFrame == true;
        latch.nutmeg |= PadReader.Button(d, PadButton.Nutmeg)?.wasPressedThisFrame == true;
        bool down = PadReader.Button(d, PadButton.Special)?.ReadValue() > (settings?.deadTrigger ?? 0.3f);
        latch.special |= down && !triggerHeld;
        triggerHeld = down;
        if (k == null) return;
        latch.tackle |= (second ? k.jKey : k.fKey).wasPressedThisFrame;
        latch.change |= (second ? k.rightShiftKey : k.leftShiftKey).wasPressedThisFrame;
        latch.skill |= (second ? k.iKey : k.rKey).wasPressedThisFrame;
        latch.nutmeg |= (second ? k.oKey : k.tKey).wasPressedThisFrame;
        latch.special |= (second ? k.pKey : k.gKey).wasPressedThisFrame;
    }

    void Track(bool pressed, bool released, ref float start, ref float until)
    {
        if (pressed) start = Time.unscaledTime;
        if (!released || start < 0) return;
        power = Mathf.Clamp01((Time.unscaledTime - start) / FullCharge);
        until = Time.unscaledTime + Buffer;   // mémorisé si le ballon arrive juste après
        start = -1;
    }

    public PlayerCommand Read()
    {
        var c = latch;
        latch = default;
        c.pass = Time.unscaledTime < passUntil;
        c.shoot = Time.unscaledTime < shootUntil;
        c.power = power;
        float x = 0, z = 0;
        var k = Keyboard.current;
        if (k != null && !second)
        {
            x = (k.dKey.isPressed ? 1 : 0) - (k.aKey.isPressed ? 1 : 0);
            z = (k.wKey.isPressed ? 1 : 0) - (k.sKey.isPressed ? 1 : 0);
        }
        if (k != null && (second || !shared))
        {
            x += (k.rightArrowKey.isPressed ? 1 : 0) - (k.leftArrowKey.isPressed ? 1 : 0);
            z += (k.upArrowKey.isPressed ? 1 : 0) - (k.downArrowKey.isPressed ? 1 : 0);
        }
        var stick = PadReader.Stick(Pad, settings?.deadLeft ?? 0.2f);
        if (settings != null) { if (settings.invertX) stick.x = -stick.x; if (settings.invertY) stick.y = -stick.y; }
        c.move = Vector3.ClampMagnitude(new Vector3(x + stick.x, 0, z + stick.y), 1f);
        return c;
    }
}
