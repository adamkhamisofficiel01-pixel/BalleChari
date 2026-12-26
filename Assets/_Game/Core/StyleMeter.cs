// Jauge de style d'une équipe (0 à 100).
public class StyleMeter
{
    public float Value { get; private set; }
    public bool Full => Value >= 100f;
    public void Add(float points) => Value = System.Math.Min(100f, Value + points);
    public void Reset() => Value = 0f;
}
