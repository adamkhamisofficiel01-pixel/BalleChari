using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public enum PadButton { Pass, Shoot, Cross, Sprint, Tackle, Slide, Jump, Nutmeg, Skill, Special, Change, View, Start }

public static class PadReader
{
    // Deux actions de contextes différents (attaque / défense) peuvent partager un bouton.
    public static string[] Defaults() => new[] { "buttonSouth", "buttonWest", "buttonEast", "rightTrigger",
        "buttonWest", "buttonEast", "buttonNorth", "buttonNorth", "rightShoulder", "leftTrigger", "leftShoulder", "select", "start" };
    public static string[] Buttons() => new[] { "buttonSouth", "buttonEast", "buttonWest", "buttonNorth", "leftShoulder",
        "rightShoulder", "leftTrigger", "rightTrigger", "select", "start", "leftStickPress", "rightStickPress" };
    public static string Label(string control)
    {
        string[] labels = { "A", "B", "X", "Y", "LB", "RB", "LT", "RT", "Select", "Start", "L3", "R3" };
        int i = System.Array.IndexOf(Buttons(), control);
        return i < 0 ? control : labels[i];
    }

    public static List<InputDevice> Devices()
    {
        var list = new List<InputDevice>();
        foreach (var g in Gamepad.all) list.Add(g);
        foreach (var j in Joystick.all) list.Add(j);
        return list;
    }

    public static InputDevice Get(int index, int preferred = 0)
    {
        var list = Devices();
        if (list.Count == 0) return null;
        var first = list[preferred < list.Count ? preferred : 0];
        if (index == 0) return first;
        list.Remove(first);
        return index - 1 < list.Count ? list[index - 1] : null;
    }

    public static ButtonControl Control(InputDevice d, string name)
    {
        if (d == null) return null;
        if (d is Gamepad) return d.TryGetChildControl<ButtonControl>(name);
        // Disposition la plus courante des manettes génériques (même ordre que Buttons()).
        string[] generic = { "button2", "button3", "trigger", "button4", "button5", "button6", "button7", "button8", "button9", "button10", "button11", "button12" };
        int i = System.Array.IndexOf(Buttons(), name);
        return i < 0 ? null : d.TryGetChildControl<ButtonControl>(generic[i]);
    }

    public static ButtonControl Button(InputDevice d, PadButton b, GameSettingsData s = null)
    {
        var map = s != null && s.bindings != null && s.bindings.Length == 13 ? s.bindings : Defaults();
        return Control(d, map[(int)b]);
    }

    public static bool Pressed(int index, PadButton b) => Button(Get(index), b)?.wasPressedThisFrame ?? false;

    public static Vector2 Stick(InputDevice d, float dead = 0.2f)
    {
        Vector2 v = d is Gamepad g ? g.leftStick.ReadValue() : d is Joystick j ? j.stick.ReadValue() : Vector2.zero;
        float size = v.magnitude;
        return size < dead ? Vector2.zero : v / size * Mathf.Clamp01((size - dead) / (0.95f - dead));
    }
}
