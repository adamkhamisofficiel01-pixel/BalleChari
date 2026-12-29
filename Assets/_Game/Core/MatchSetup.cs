using UnityEngine;

// Choix faits dans le menu.
public class MatchSessionConfig
{
    public bool twoPlayers, knockout;
    public int minutes = 6, goals = 3, ball, arena;
    public int[] jersey = { 0, 1 }, captain = { 0, 1 };
}

// Données du jeu : ajoutez ici maillots, ballons et capitaines.
public class Catalog
{
    public readonly (string name, Color field, Color keeper)[] jerseys =
    {
        ("Bleus", Color.blue, Color.cyan), ("Rouges", Color.red, Color.magenta),
        ("Or", new Color(1f, 0.75f, 0f), new Color(0.3f, 0.2f, 0f)), ("Verts", new Color(0f, 0.55f, 0.2f), Color.green),
        ("Noirs", new Color(0.08f, 0.08f, 0.1f), Color.gray), ("Blancs", Color.white, new Color(1f, 0.5f, 0f)),
    };
    public readonly string[] balls = { "Classique", "Orange", "Soleil", "Savane", "Rubis", "Nuit", "Néon", "Or", "Violet", "Tappi" };
    public readonly (string name, float speed, float shot)[] captains =
    {
        ("Le Magicien gaucher", 1.15f, 1.1f), ("La Flèche", 1.3f, 1f), ("Le Canonnier", 1f, 1.3f),
        ("Le Lion du Chari", 1.15f, 1.15f), ("Le Gamin du quartier", 1.2f, 1.05f),
    };
}
