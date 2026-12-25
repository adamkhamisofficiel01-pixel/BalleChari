using UnityEngine;

// Seul endroit qui crée le visuel : on remplacera les formes par des modèles 3D ici.
public static class Factory
{
    public static GameObject Shape(PrimitiveType type, string name, Vector3 pos, Vector3 scale, Color color)
    {
        var go = GameObject.CreatePrimitive(type);
        go.name = name;
        go.transform.position = pos;
        go.transform.localScale = scale;
        go.GetComponent<Renderer>().material.color = color;
        return go;
    }
}
