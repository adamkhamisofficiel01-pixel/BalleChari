using UnityEngine;

// Tous les réglages persistants.
[System.Serializable]
public class GameSettingsData
{
    public bool musicOn = true, slowMotion = true;
    public float music = 0.6f, effects = 0.8f, voice = 1f, fov, lookAhead = 0.25f;
    public int camera;

    public static GameSettingsData Load()
    {
        var data = new GameSettingsData();
        JsonUtility.FromJsonOverwrite(PlayerPrefs.GetString("settings", "{}"), data);
        return data;
    }
    public void Save() => PlayerPrefs.SetString("settings", JsonUtility.ToJson(this));
}
