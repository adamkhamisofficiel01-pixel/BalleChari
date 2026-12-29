using UnityEngine;

// Aperçu 3D tournant du ballon et des deux maillots, loin du terrain.
public partial class MatchManager
{
    Camera previewCam;
    Transform previewBall;
    readonly Transform[] shirts = new Transform[2];

    Transform Part(PrimitiveType type, Vector3 pos, Vector3 scale, Transform parent = null)
    {
        var go = Factory.Shape(type, "Apercu", pos, scale, Color.white);
        Destroy(go.GetComponent<Collider>());
        if (parent != null) go.transform.SetParent(parent, true);
        return go.transform;
    }

    void BuildPreview()
    {
        var o = new Vector3(0, -500, 0);
        previewCam = new GameObject("CameraApercu").AddComponent<Camera>();
        previewCam.transform.position = o + Vector3.back * 7;
        previewCam.fieldOfView = 35;
        previewCam.clearFlags = CameraClearFlags.SolidColor;
        previewCam.backgroundColor = new Color(0.07f, 0.09f, 0.16f);
        previewCam.targetTexture = new RenderTexture(720, 360, 24);
        previewBall = Part(PrimitiveType.Sphere, o, Vector3.one * 1.5f);
        for (int t = 0; t < 2; t++)
        {
            var c = o + Vector3.right * (t == 0 ? -2.5f : 2.5f);
            var root = new GameObject("Maillot").transform;
            root.position = c;
            Part(PrimitiveType.Cube, c, new Vector3(1.1f, 1.6f, 0.5f), root);
            foreach (int s in new[] { -1, 1 })
                Part(PrimitiveType.Cube, c + new Vector3(s * 0.8f, 0.5f, 0), new Vector3(0.6f, 0.45f, 0.45f), root).rotation = Quaternion.Euler(0, 0, -s * 30);
            shirts[t] = root;
        }
    }

    void UpdatePreview()
    {
        var screen = router.Current;
        previewCam.enabled = state == State.Menu && (screen == GameFlowState.BallChoice || screen == GameFlowState.Jerseys || screen == GameFlowState.Hub);
        if (!previewCam.enabled) return;
        previewBall.GetComponent<Renderer>().material.mainTexture = Resources.Load<Texture2D>("Balls/" + setup.ball);
        previewBall.Rotate(0, 60 * Time.unscaledDeltaTime, 0);
        for (int t = 0; t < 2; t++)
        {
            shirts[t].rotation = Quaternion.Euler(0, Mathf.Sin(Time.unscaledTime * 1.2f) * 40, 0);
            foreach (var r in shirts[t].GetComponentsInChildren<Renderer>())
                r.material.color = catalog.jerseys[setup.jersey[t]].field;
        }
    }
}
