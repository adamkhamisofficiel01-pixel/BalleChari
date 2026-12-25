// Tous les réglages sont ici : modifiez-les sans toucher au reste.
[System.Serializable]
public class MatchConfig
{
    public float length = 40f, width = 24f, goalWidth = 6f;
    public int fieldPlayers = 5;               // + 1 gardien
    public float playerSpeed = 6f, aiSpeed = 5f, keeperSpeed = 4.5f;
    public float passSpeed = 14f, shootSpeed = 22f;
    public float controlRadius = 1.1f, protectTime = 0.8f;
}
