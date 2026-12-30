using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// Tampon de 3 secondes rejoué au ralenti après un but.
public partial class MatchManager
{
    readonly List<(Vector3 pos, Quaternion rot)[]> frames = new List<(Vector3, Quaternion)[]>();
    float replayTime;
    int tick, replayTeam;
    public bool Replaying => state == State.Replay;

    void Record()
    {
        if (++tick % 2 != 0) return;
        var frame = new (Vector3, Quaternion)[players.Count + 1];
        for (int i = 0; i < players.Count; i++) frame[i] = (players[i].transform.position, players[i].transform.rotation);
        frame[players.Count] = (Ball.position, Quaternion.identity);
        frames.Add(frame);
        if (frames.Count > 75) frames.RemoveAt(0);
    }

    bool StartReplay(int kickoffTeam)
    {
        if (!settings.replay || frames.Count < 10) return false;
        state = State.Replay; replayTeam = kickoffTeam; replayTime = 0;
        Owner = null;
        SetBallFree(true);
        Ball.linearVelocity = Vector3.zero; Ball.isKinematic = true;
        foreach (var p in players) { p.body.linearVelocity = Vector3.zero; p.body.isKinematic = true; }
        message = "REPLAY  (passe pour continuer)";
        return true;
    }

    void PlayReplay()
    {
        if (!Replaying || paused) return;
        replayTime += Time.unscaledDeltaTime * 25f * 0.6f;
        var k = Keyboard.current;
        bool skip = replayTime > 8 && ((k != null && (k.eKey.wasPressedThisFrame || k.kKey.wasPressedThisFrame))
            || PadReader.Pressed(0, PadButton.Pass) || PadReader.Pressed(1, PadButton.Pass));
        int index = (int)replayTime;
        if (skip || index >= frames.Count)
        {
            StopReplay();
            Kickoff(replayTeam, "Engagement");
            return;
        }
        var frame = frames[index];
        for (int i = 0; i < players.Count; i++) players[i].transform.SetPositionAndRotation(frame[i].pos, frame[i].rot);
        Ball.transform.position = Ball.position = frame[players.Count].pos;
    }

    // Rend la main à la physique (fin normale, retour au menu ou nouveau match).
    void StopReplay()
    {
        frames.Clear(); keyboard.Clear(); keyboard2.Clear();
        foreach (var p in players) p.body.isKinematic = false;
        Ball.isKinematic = false;
    }
}
