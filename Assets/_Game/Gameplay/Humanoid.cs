using UnityEngine;

// Visuel seul : la physique et les règles restent sur la capsule, devenue invisible.
public class Humanoid : MonoBehaviour, IPlayerVisual
{
    Footballer player;
    Transform root, legL, legR, armL, armR;
    Animator animator;
    Vector3 last;
    float phase, speed, kickSeen, armsUntil, windupUntil;

    public void PowerShot(float windup)
    {
        if (animator != null) animator.SetTrigger("PowerShot");
        windupUntil = Time.time + windup;
    }

    public void Trick(TrickKind kind)
    {
        if (animator != null) animator.SetTrigger(kind.ToString());
        else if (kind == TrickKind.Lift) player.kickAt = Time.time;
    }

    public void Aerial(AerialKind kind)
    {
        if (animator != null) animator.SetTrigger(kind.ToString());
        else if (kind == AerialKind.Header) armsUntil = Time.time + 0.4f;
    }

    public void Build(Color skin)
    {
        player = GetComponent<Footballer>();
        var shirt = GetComponent<Renderer>().material;   // maillot et pluie suivent tout seuls
        GetComponent<Renderer>().enabled = false;
        root = new GameObject("Visuel").transform;
        root.SetParent(transform, false);
        last = transform.position;

        var prefab = Resources.Load<GameObject>("Models/Joueur");
        if (prefab != null)
        {
            var model = Instantiate(prefab, root);
            model.transform.localPosition = Vector3.down;
            foreach (var c in model.GetComponentsInChildren<Collider>()) Destroy(c);
            animator = model.GetComponentInChildren<Animator>();
            return;
        }
        Part(root, PrimitiveType.Capsule, new Vector3(0, 0.22f, 0), new Vector3(0.6f, 0.4f, 0.38f), shirt, default);
        Part(root, PrimitiveType.Sphere, new Vector3(0, 0.8f, 0), Vector3.one * 0.4f, null, skin);
        Part(root, PrimitiveType.Sphere, new Vector3(0, 0.93f, -0.03f), new Vector3(0.38f, 0.2f, 0.38f), null, Color.black);
        Part(root, PrimitiveType.Cube, new Vector3(0, -0.14f, 0), new Vector3(0.5f, 0.25f, 0.34f), null, new Color(0.08f, 0.08f, 0.12f));
        legL = Limb(-0.15f, -0.15f, 0.82f, 0.2f, null, skin, true);
        legR = Limb(0.15f, -0.15f, 0.82f, 0.2f, null, skin, true);
        armL = Limb(-0.4f, 0.48f, 0.62f, 0.15f, shirt, default, false);
        armR = Limb(0.4f, 0.48f, 0.62f, 0.15f, shirt, default, false);
    }

    // Membre articulé : le pivot est à la hanche ou à l'épaule.
    Transform Limb(float x, float y, float length, float width, Material mat, Color color, bool shoe)
    {
        var pivot = new GameObject("Membre").transform;
        pivot.SetParent(root, false);
        pivot.localPosition = new Vector3(x, y, 0);
        Part(pivot, PrimitiveType.Capsule, new Vector3(0, -length / 2, 0), new Vector3(width, length / 2, width), mat, color);
        if (shoe) Part(pivot, PrimitiveType.Cube, new Vector3(0, -length, 0.08f), new Vector3(0.22f, 0.12f, 0.38f), null, Color.white);
        return pivot;
    }

    void Part(Transform parent, PrimitiveType type, Vector3 pos, Vector3 scale, Material mat, Color color)
    {
        var go = GameObject.CreatePrimitive(type);
        Destroy(go.GetComponent<Collider>());
        go.name = "Corps";
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        go.transform.localScale = scale;
        var r = go.GetComponent<Renderer>();
        if (mat != null) r.sharedMaterial = mat; else r.material.color = color;
    }

    void LateUpdate()
    {
        float dt = Time.deltaTime;
        if (dt <= 0) return;
        Vector3 move = transform.position - last; move.y = 0;
        last = transform.position;
        speed = Mathf.Lerp(speed, Mathf.Min(move.magnitude / dt, 12f), 12f * dt);
        bool tilted = Quaternion.Angle(transform.rotation, Quaternion.identity) > 1f;
        var facing = tilted || player.facing.sqrMagnitude < 0.01f ? Quaternion.identity : Quaternion.LookRotation(player.facing);
        root.localRotation = tilted ? facing : Quaternion.Slerp(root.localRotation, facing, 18f * dt);

        bool kicked = player.kickAt > kickSeen;
        if (kicked) kickSeen = player.kickAt;
        if (animator != null)
        {
            animator.SetFloat("Speed", speed);
            if (kicked) animator.SetTrigger("Kick");
            return;
        }
        phase += speed * dt * 2.2f;
        float swing = Mathf.Sin(phase) * Mathf.Clamp01(speed / 6f) * 48f;
        legL.localRotation = Quaternion.Euler(swing, 0, 0);
        legR.localRotation = Quaternion.Euler(Time.time - player.kickAt < 0.22f ? -75f : -swing, 0, 0);
        armL.localRotation = Quaternion.Euler(-swing * 0.8f, 0, -10);
        armR.localRotation = Quaternion.Euler(swing * 0.8f, 0, 10);
        if (Time.time < player.juggleUntil) legR.localRotation = Quaternion.Euler(-35f - 30f * Mathf.Abs(Mathf.Sin(Time.time * 9f)), 0, 0);
        if (Time.time < windupUntil)   // élan : jambe armée loin derrière
        {
            legR.localRotation = Quaternion.Euler(80, 0, 0);
            armL.localRotation = Quaternion.Euler(-60, 0, -40);
        }
        if (Time.time < armsUntil) { armL.localRotation = Quaternion.Euler(0, 0, -75); armR.localRotation = Quaternion.Euler(0, 0, 75); }
    }
}
