// Tous les réglages sont ici : modifiez-les sans toucher au reste.
[System.Serializable]
public class MatchConfig
{
    public float length = 40f, width = 24f, goalWidth = 6f;
    public int fieldPlayers = 5;               // + 1 gardien
    public float playerSpeed = 6f, aiSpeed = 5f, keeperSpeed = 4.5f;
    public float passSpeed = 14f, shootSpeed = 22f;
    public float halfDuration = 180f;          // secondes
    public float tackleSpeed = 11f, tackleTime = 0.25f, tackleStun = 0.8f, tackleReach = 1.4f;
    public float diveSpeed = 6f, keeperReaction = 0.25f;
    public int difficulty = 1;                 // 0 facile, 1 normal, 2 difficile (équipe rouge)
    public float[] aiSpeeds = { 4.2f, 5f, 5.8f };
    public float[] aiTackle = { 0.012f, 0.03f, 0.05f };
    public float dribbleSpeed = 10f, dribbleTime = 0.35f, skillCooldown = 1.2f, specialSpeed = 32f;
    public float wetAfter = 120f;              // Tappi : maillots mouillés (secondes de jeu)
    public float controlRadius = 1.1f, protectTime = 0.8f;
}
