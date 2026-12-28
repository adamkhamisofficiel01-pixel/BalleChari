using UnityEngine;
using Unity.Scripting.LifecycleManagement;

// Fiche d'un stade du monde : ambiance ici, décor dans WorldArena.
[NoAutoStaticsCleanup]
public class ArenaProfile
{
    public string name;
    public Color floor, wall, ground, sky, sun, ambient;
    public float sunAngle, sunPower;
    public Color[] fans;

    static Color H(string hex) { ColorUtility.TryParseHtmlString("#" + hex, out var c); return c; }

    static ArenaProfile P(string name, string colors, float angle, float power, string fans)
    {
        var c = colors.Split(' ');
        return new ArenaProfile {
            name = name, floor = H(c[0]), wall = H(c[1]), ground = H(c[2]), sky = H(c[3]), sun = H(c[4]), ambient = H(c[5]),
            sunAngle = angle, sunPower = power, fans = System.Array.ConvertAll(fans.Split(' '), H) };
    }

    //                                 sol    murs   alentour ciel  soleil ambiance
    public static readonly ArenaProfile[] All = {
        P("Rio (Brésil)",          "3F8F6B F2C230 8C7A55 7EC8F0 FFF0C8 80868C", 50, 1.2f, "F7D51D 1E9E4A 1F5FBF FFFFFF"),
        P("Buenos Aires (Argentine)", "7D8288 3A8FD6 6E5F55 A9CDEB FFE8C0 80807E", 40, 1.1f, "75AADB FFFFFF 75AADB 222222"),
        P("Miami",                 "3E8E9C F28BB0 D9C39A F59E7A FFB480 8C6E7A", 14, 1.1f, "FF6FA5 39D0C8 FFD166 FFFFFF"),
        P("New York",              "55585E 8A4B3A 33353A 9FB4C8 E8ECF2 70767E", 45, 0.9f, "222222 C0392B 2C3E50 7F8C8D"),
        P("Paris (France)",        "7A7F86 E6DCC3 8E877C BFD6E8 FFF2DC 828488", 35, 1.0f, "1F3C88 FFFFFF D7263D 333333"),
        P("Tokyo (Japon)",         "3A3F55 232838 15171F 141433 8FA0FF 6A6A90", 55, 0.5f, "FF3CAC 2BD9FE EEEEEE 111111"),
        P("Istanbul (Turquie)",    "6F6A66 B5523B 7A6450 F0A868 FFC080 8A7068", 18, 1.1f, "C8102E FFFFFF 1D3557 E9C46A"),
    };
}
