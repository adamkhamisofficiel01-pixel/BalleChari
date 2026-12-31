using UnityEngine;
using UnityEngine.InputSystem;

public struct PlayerCommand { public Vector3 move; public bool pass, shoot, tackle, change, skill, nutmeg, special, block, cross, slide, sprint, press, jump, auto, lift, juggle; public float power; }

public interface ICommandSource { PlayerCommand Read(); }

public class KeyboardInput : ICommandSource
{
    const float Buffer = 0.18f, FullCharge = 0.8f;
    public bool shared;              // true : clavier partagé à deux
    readonly bool second;
    PlayerCommand latch;
    public GameSettingsData settings;
    bool triggerHeld, stickUp;
    InputDevice Pad => PadReader.Get(Index, settings?.device ?? 0);
    float passStart = -1, shootStart = -1, crossStart = -1, passUntil, shootUntil, crossUntil, power;
    public bool canCharge = true;    // faux en défense : aucune jauge

    public KeyboardInput(bool second = false) => this.second = second;
    int Index => second ? 1 : 0;

    public void Clear() { latch = default; passStart = shootStart = crossStart = -1; passUntil = shootUntil = crossUntil = 0; }
    public void Consume() => passUntil = shootUntil = crossUntil = 0;

    // Jauge en cours de charge (0 à 1).
    public float Charge
    {
        get
        {
            float start = Mathf.Max(passStart, Mathf.Max(shootStart, crossStart));
            return start < 0 ? 0 : Mathf.Clamp01((Time.unscaledTime - start) / FullCharge);
        }
    }

    public void Poll()
    {
        var k = Keyboard.current;
        var d = Pad;
        var passPad = PadReader.Button(d, PadButton.Pass, settings);
        var shootPad = PadReader.Button(d, PadButton.Shoot, settings);
        var passKey = k == null ? null : second ? k.kKey : k.eKey;
        var shootKey = k == null ? null : second ? k.lKey : k.spaceKey;

        Track(passKey?.wasPressedThisFrame == true || passPad?.wasPressedThisFrame == true,
              passKey?.wasReleasedThisFrame == true || passPad?.wasReleasedThisFrame == true, ref passStart, ref passUntil);
        Track(shootKey?.wasPressedThisFrame == true || shootPad?.wasPressedThisFrame == true,
              shootKey?.wasReleasedThisFrame == true || shootPad?.wasReleasedThisFrame == true, ref shootStart, ref shootUntil);

        bool Pad1(PadButton b) => PadReader.Button(d, b, settings)?.wasPressedThisFrame == true;
        var crossPad = PadReader.Button(d, PadButton.Cross, settings);
        var crossKey = k == null ? null : second ? k.nKey : k.xKey;
        Track(crossKey?.wasPressedThisFrame == true || crossPad?.wasPressedThisFrame == true,
              crossKey?.wasReleasedThisFrame == true || crossPad?.wasReleasedThisFrame == true, ref crossStart, ref crossUntil);
        latch.tackle |= Pad1(PadButton.Tackle);
        latch.slide |= Pad1(PadButton.Slide);
        latch.nutmeg |= Pad1(PadButton.Nutmeg);
        latch.skill |= Pad1(PadButton.Skill);
        latch.change |= Pad1(PadButton.Change);
        bool down = PadReader.Button(d, PadButton.Special, settings)?.ReadValue() > (settings?.deadTrigger ?? 0.3f);
        latch.special |= down && !triggerHeld;
        triggerHeld = down;
        // Stick droit : haut = levée en cloche, bas ou R3 = jonglage.
        var right = d is Gamepad g ? g.rightStick.ReadValue() : Vector2.zero;
        latch.lift |= right.y > 0.7f && !stickUp;
        latch.juggle |= right.y < -0.7f && !stickUp || d is Gamepad pad && pad.rightStickButton.wasPressedThisFrame;
        stickUp = Mathf.Abs(right.y) > 0.5f;
        if (k == null) return;
        latch.juggle |= (second ? k.digit9Key : k.digit1Key).wasPressedThisFrame;
        latch.lift |= (second ? k.digit0Key : k.digit2Key).wasPressedThisFrame;
        latch.tackle |= (second ? k.jKey : k.fKey).wasPressedThisFrame;
        latch.slide |= (second ? k.hKey : k.vKey).wasPressedThisFrame;
        latch.change |= (second ? k.rightShiftKey : k.leftShiftKey).wasPressedThisFrame;
        latch.skill |= (second ? k.iKey : k.rKey).wasPressedThisFrame;
        latch.nutmeg |= (second ? k.oKey : k.tKey).wasPressedThisFrame;
        latch.special |= (second ? k.pKey : k.gKey).wasPressedThisFrame;
    }

    void Track(bool pressed, bool released, ref float start, ref float until)
    {
        if (!canCharge) { start = -1; return; }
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
        c.cross = Time.unscaledTime < crossUntil;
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
        var sprint = PadReader.Button(Pad, PadButton.Sprint, settings);
        c.sprint = sprint?.ReadValue() > (settings?.deadTrigger ?? 0.3f) || k != null && (second ? k.rightCtrlKey : k.leftCtrlKey).isPressed;
        c.press = PadReader.Button(Pad, PadButton.Press, settings)?.isPressed == true || k != null && (second ? k.kKey : k.eKey).isPressed;
        var stick = PadReader.Stick(Pad, settings?.deadLeft ?? 0.2f);
        if (settings != null) { if (settings.invertX) stick.x = -stick.x; if (settings.invertY) stick.y = -stick.y; }
        c.move = Vector3.ClampMagnitude(new Vector3(x + stick.x, 0, z + stick.y), 1f);
        return c;
    }
}
