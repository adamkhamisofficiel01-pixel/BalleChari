using UnityEngine;

// Musique, ambiance et commentaire. Un dossier vide reste simplement silencieux.
public class AudioHub : MonoBehaviour
{
    public float music = 0.6f, effects = 0.8f, voice = 1f;
    public bool paused;
    AudioSource musicSource, crowdSource, voiceSource;
    AudioClip last;

    void Awake()
    {
        musicSource = Source(true); crowdSource = Source(true); voiceSource = Source(false);
    }

    AudioSource Source(bool loop)
    {
        var s = gameObject.AddComponent<AudioSource>();
        s.loop = loop; s.playOnAwake = false;
        return s;
    }

    AudioClip Pick(string folder)
    {
        var clips = Resources.LoadAll<AudioClip>("Audio/" + folder);
        if (clips.Length == 0) return null;
        int i = Random.Range(0, clips.Length);
        if (clips[i] == last) i = (i + 1) % clips.Length;   // pas deux fois de suite
        return last = clips[i];
    }

    public void Say(string folder)
    {
        var clip = Pick(folder);
        if (clip == null) return;
        voiceSource.Stop();
        voiceSource.clip = clip;
        voiceSource.Play();
    }

    public void Menu() { Loop(musicSource, Pick("musique_menu")); Loop(crowdSource, null); }

    // Un dossier "stade_0", "stade_1"... donne sa propre musique à un terrain.
    public void Match(int arena)
    {
        Loop(musicSource, Pick("stade_" + arena) ?? Pick("musique_match"));
        Loop(crowdSource, Pick("foule"));
    }

    void Loop(AudioSource s, AudioClip clip)
    {
        if (s.clip == clip && s.isPlaying) return;
        s.clip = clip; s.volume = 0;
        if (clip != null) s.Play(); else s.Stop();
    }

    void Update()
    {
        float duck = paused ? 0.25f : 1f, step = Time.unscaledDeltaTime;
        musicSource.volume = Mathf.MoveTowards(musicSource.volume, music * duck, step);   // fondu
        crowdSource.volume = Mathf.MoveTowards(crowdSource.volume, effects * duck, step);
        voiceSource.volume = voice;
    }
}
