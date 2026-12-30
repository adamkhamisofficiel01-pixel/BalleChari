using UnityEngine;

public class GoalSlowMotion : MatchFeature
{
    readonly GameSettingsData settings;
    float until;
    public GoalSlowMotion(GameSettingsData s) => settings = s;

    public override void Goal(int team)
    {
        if (settings == null || !settings.slowMotion) return;
        Time.timeScale = 0.3f;
        until = Time.unscaledTime + 1.5f;
    }
    public override void Tick() { if (until > 0 && Time.unscaledTime >= until) ResetState(); }
    public override void ResetState() { until = 0; Time.timeScale = 1f; }
}
