using UnityEngine;

public class BallContact : MonoBehaviour
{
    public System.Action wall;
    void OnCollisionEnter(Collision c) { if (c.gameObject.name == "Mur") wall?.Invoke(); }
}
