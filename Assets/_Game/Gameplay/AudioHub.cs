using UnityEngine;

// Musique, ambiance et commentaire. Un dossier vide reste simplement silencieux.
public class AudioHub : MonoBehaviour
{
    public float music = 0.6f, effects = 0.8f, voice = 1f;
    public bool paused;
    AudioSource musicSource, crowdSource, voiceSource, sfxSource;
    readonly System.Collections.Generic.List<AudioClip> menuTracks = new System.Collections.Generic.List<AudioClip>();
    AudioClip goalSound, clickSound, lastTrack;
    bool inMenu;
    AudioClip last;

    void Awake()
    {
        musicSource = Source(true); crowdSource = Source(true); voiceSource = Source(false); sfxSource = Source(false);
        // Liste de l'Inspector + tous les fichiers des dossiers, quels que soient leurs noms.
        var playlist = Resources.Load<AudioPlaylist>("Audio/Playlist");
        if (playlist != null && playlist.menuMusic != null)
            foreach (var c in playlist.menuMusic) Add(c);
        foreach (var c in Resources.LoadAll<AudioClip>("Audio/Menu")) Add(c);
        foreach (var c in Resources.LoadAll<AudioClip>("Audio/musique_menu")) Add(c);
        goalSound = Pick("sfx_but");
        clickSound = Pick("sfx_clic");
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

    void Add(AudioClip c) { if (c != null && !menuTracks.Contains(c)) menuTracks.Add(c); }

    public void Click() { if (clickSound != null) sfxSource.PlayOneShot(clickSound, effects); }
    public void Goal() { if (goalSound != null) sfxSource.PlayOneShot(goalSound, effects); }

    public void Menu()
    {
        inMenu = true;
        Loop(crowdSource, null);
        NextMenuTrack(true);
    }

    void NextMenuTrack(bool randomStart)
    {
        if (menuTracks.Count == 0) { Loop(musicSource, null); return; }
        int i = Random.Range(0, menuTracks.Count);
        if (menuTracks.Count > 1 && menuTracks[i] == lastTrack) i = (i + 1) % menuTracks.Count;
        lastTrack = menuTracks[i];
        musicSource.loop = false;   // à la fin, un autre morceau est tiré au sort
        musicSource.Stop();
        musicSource.clip = lastTrack;
        musicSource.volume = 0;
        musicSource.time = randomStart ? Random.Range(0f, lastTrack.length * 0.7f) : 0f;
        musicSource.Play();
    }

    // Un dossier "stade_0", "stade_1"... donne sa propre musique à un terrain.
    public void Match(int arena)
    {
        inMenu = false;
        musicSource.loop = true;
        musicSource.Stop();
        Loop(musicSource, Pick("stade_" + arena) ?? Pick("musique_match"));
        if (musicSource.clip != null && musicSource.isPlaying)
            musicSource.time = Random.Range(0f, musicSource.clip.length * 0.7f);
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
        if (inMenu && Application.isFocused && !musicSource.isPlaying && menuTracks.Count > 0) NextMenuTrack(false);
    }
}
