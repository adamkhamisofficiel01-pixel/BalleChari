using UnityEngine;
using UnityEngine.InputSystem;

// C ou bouton Select : changer de vue. Molette : zoom.
public class CameraRig : MonoBehaviour
{
    public MatchManager match;
    // nom, distance, hauteur, suivi du ballon
    readonly (string name, float dist, float height, float follow)[] views =
    {
        ("Street PSP", 26, 13, 0.85f), ("Large 2J", 42, 22, 0.35f), ("Haute", 32, 37, 0.4f),
    };
    float zoom, baseFov = 55;
    Vector3 target, speed;

    void LateUpdate()
    {
        var cam = GetComponent<Camera>();
        if (match.InMenu || match.Paused && match.Overview)   // lent survol du stade choisi
        {
            var orbit = Quaternion.Euler(0, Mathf.Sin(Time.unscaledTime * 0.15f) * 35, 0);
            transform.position = orbit * new Vector3(0, 20, -46);
            transform.LookAt(new Vector3(0, 3, 2));
            cam.fieldOfView = 55;
            return;
        }
        if (match.Replaying)   // caméra dédiée au replay
        {
            var focus = match.Ball.transform.position;
            transform.position = focus + new Vector3(-Mathf.Sign(focus.x) * 7f, 4f, -9f);
            transform.LookAt(focus);
            cam.fieldOfView = 40;
            return;
        }
        var k = Keyboard.current;
        if ((k != null && k.cKey.wasPressedThisFrame) || PadReader.Pressed(0, PadButton.View))
            match.cameraView++;
        var mouse = Mouse.current;
        if (mouse != null) zoom = Mathf.Clamp(zoom - mouse.scroll.ReadValue().y * 3f, -18, 18);

        var v = views[match.cameraView % views.Length];
        var ball = match.Ball.position;
        var velocity = match.Ball.isKinematic ? Vector3.zero : match.Ball.linearVelocity;
        // Anticipation : la caméra regarde un peu devant le ballon.
        float ahead = Mathf.Clamp(velocity.x * match.settings.lookAhead, -4f, 4f);
        var wanted = new Vector3(ball.x * v.follow + ahead, 1.5f, ball.z * 0.3f);
        if (match.Paused) target = wanted;
        else target = Vector3.SmoothDamp(target, wanted, ref speed, 0.25f);
        transform.position = target + new Vector3(0, v.height - 1.5f, -v.dist);
        transform.LookAt(target);
        float fov = 52 + match.settings.fov + zoom + Mathf.Clamp(velocity.magnitude * 0.3f, 0, 8) + match.PlayerSpread * 0.6f;
        baseFov = Mathf.Lerp(baseFov, Mathf.Clamp(fov, 30, 80), 4 * Time.unscaledDeltaTime);
        cam.fieldOfView = baseFov - match.Punch * 9f;   // zoom Power Shot
    }

    void OnGUI()
    {
        if (!match.InMenu)
            GUI.Label(new Rect(20, Screen.height - 30, 600, 24), $"Vue : {views[match.cameraView % views.Length].name}  (C : changer, molette : zoom)");
    }
}
