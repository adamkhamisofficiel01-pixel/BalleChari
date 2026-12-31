using UnityEngine;

// Tous les réglages persistants.
[System.Serializable]
public class GameSettingsData
{
    public bool musicOn = true, slowMotion = true, replay = true;
    public float music = 0.6f, effects = 0.8f, voice = 1f, fov, lookAhead = 0.25f;
    public int camera, device, cursor, defense1, defense2;
    public string[] padMap;
    public bool reduceShake;
    public int passMode = 2;    // 0 désactivée, 1 légère, 2 assistée
    public float cursorSize = 1f, cursorOpacity = 0.9f;
    public float deadLeft = 0.2f, deadTrigger = 0.3f;
    public bool invertX, invertY, assistShot, assistDefense, assistRecover;

    public static GameSettingsData Load()
    {
        var data = new GameSettingsData();
        JsonUtility.FromJsonOverwrite(PlayerPrefs.GetString("settings", "{}"), data);
        return data;
    }
    public void Save() => PlayerPrefs.SetString("settings", JsonUtility.ToJson(this));
}
