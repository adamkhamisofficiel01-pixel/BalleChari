using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public enum PadButton { Pass, Shoot, Tackle, Nutmeg, Change, Skill, Special, View, Start }

// Lit les manettes reconnues (Gamepad) et les manettes génériques (Joystick). Branchement à chaud.
public static class PadReader
{
    public static List<InputDevice> Devices()
    {
        var list = new List<InputDevice>();
        foreach (var g in Gamepad.all) list.Add(g);
        foreach (var j in Joystick.all) list.Add(j);
        return list;
    }

    // Le joueur 1 prend la manette choisie, le joueur 2 la suivante.
    public static InputDevice Get(int index, int preferred = 0)
    {
        var list = Devices();
        if (list.Count == 0) return null;
        var first = list[preferred < list.Count ? preferred : 0];
        if (index == 0) return first;
        list.Remove(first);
        return index - 1 < list.Count ? list[index - 1] : null;
    }

    public static ButtonControl Button(InputDevice d, PadButton b)
    {
        if (d is Gamepad g)
        {
            ButtonControl[] map = { g.buttonSouth, g.buttonWest, g.buttonEast, g.buttonNorth, g.leftShoulder,
                                    g.rightShoulder, g.rightTrigger, g.selectButton, g.startButton };
            return map[(int)b];
        }
        // Disposition la plus courante des manettes génériques.
        string[] names = { "button2", "trigger", "button3", "button4", "button5", "button6", "button8", "button9", "button10" };
        return d?.TryGetChildControl<ButtonControl>(names[(int)b]);
    }

    public static bool Pressed(int index, PadButton b) => Button(Get(index), b)?.wasPressedThisFrame ?? false;

    public static Vector2 Stick(InputDevice d, float dead = 0.2f)
    {
        Vector2 v = d is Gamepad g ? g.leftStick.ReadValue() : d is Joystick j ? j.stick.ReadValue() : Vector2.zero;
        float size = v.magnitude;
        return size < dead ? Vector2.zero : v / size * Mathf.Clamp01((size - dead) / (0.95f - dead));   // zone morte
    }

    // Pour le diagnostic : nom du bouton actuellement enfoncé.
    public static string Held()
    {
        foreach (var d in Devices())
            foreach (var c in d.allControls)
                if (c is ButtonControl b && b.isPressed) return c.name;
        return "-";
    }
}
