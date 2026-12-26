using UnityEngine;
using UnityEngine.InputSystem;

// C : changer de vue. Molette ou Page préc./suiv. : zoomer et dézoomer.
public class CameraRig : MonoBehaviour
{
    // nom, angle horizontal, distance, hauteur, suit le ballon
    readonly (string name, float yaw, float dist, float height, float follow)[] views =
    {
        ("Télé", 0, 36, 17, 0f),
        ("Proche", 0, 25, 10, 0.8f),
        ("Diagonale", 28, 36, 16, 0.3f),
        ("Haute", 0, 26, 32, 0.3f),
    };
    int view;
    float fov = 55;
    public MatchManager match;

    void LateUpdate()
    {
        var k = Keyboard.current;
        if (k != null)
        {
            if (k.cKey.wasPressedThisFrame) view = (view + 1) % views.Length;
            if (k.pageUpKey.wasPressedThisFrame) fov -= 6;
            if (k.pageDownKey.wasPressedThisFrame) fov += 6;
        }
        var mouse = Mouse.current;
        if (mouse != null)
        {
            float wheel = mouse.scroll.ReadValue().y;
            if (wheel != 0) fov -= Mathf.Sign(wheel) * 3;
        }
        fov = Mathf.Clamp(fov, 30, 75);

        var v = views[view];
        var target = new Vector3(match.Ball.position.x * v.follow, 3, 1);
        var pos = target + Quaternion.Euler(0, v.yaw, 0) * new Vector3(0, v.height - 3, -v.dist);
        transform.position = Vector3.Lerp(transform.position, pos, 6 * Time.unscaledDeltaTime);
        transform.rotation = Quaternion.LookRotation(target - pos);
        GetComponent<Camera>().fieldOfView = fov;
    }

    void OnGUI() => GUI.Label(new Rect(20, Screen.height - 30, 600, 24),
        $"Vue : {views[view].name}  (C : changer, molette : zoom)");
}
