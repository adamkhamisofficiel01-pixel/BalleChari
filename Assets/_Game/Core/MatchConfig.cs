// Tous les réglages sont ici : modifiez-les sans toucher au reste.
[System.Serializable]
public class MatchConfig
{
    public float length = 44f, width = 28f, goalWidth = 6f;
    public int fieldPlayers = 5;               // + 1 gardien
    public float playerSpeed = 6f, aiSpeed = 5f, keeperSpeed = 4.5f;
    public float passSpeed = 14f, shootSpeed = 22f;
    public float halfDuration = 180f;          // secondes
    public float tackleSpeed = 11f, tackleTime = 0.25f, tackleStun = 0.8f, tackleReach = 1.4f;
    public float diveSpeed = 5f, keeperReaction = 0.33f;
    public int difficulty = 1;                 // 0 facile, 1 normal, 2 difficile (équipe rouge)
    public float[] aiSpeeds = { 4.2f, 5f, 5.8f };
    public float[] aiTackle = { 0.012f, 0.03f, 0.05f };
    public float dribbleSpeed = 10f, dribbleTime = 0.35f, skillCooldown = 1.2f, specialSpeed = 32f;
    public float wetAfter = 120f;              // Tappi : maillots mouillés (secondes de jeu)
    public int jogaPerTeam = 2;                // même nombre pour les deux équipes
    public float jogaSpeed = 1.2f, jogaCooldown = 0.6f, jogaProtect = 0.75f, jogaControl = 1.2f;
    public float blockTime = 0.6f, jumpTime = 0.55f, defendCooldown = 1f, tackleCooldown = 1.2f;
    public float runFactor = 0.85f, sprintFactor = 1.3f, sprintDuration = 4f, recoverDuration = 7f;
    public float standReach = 1.5f;
    // Pressing (mode Classique) : réactivité, vitesse et limites.
    public float pressRange = 14f, pressSpeed = 1f, pressBlend = 0.9f, pressTackleDelay = 1.6f;
    // Contre automatique au moment d'un tir adverse.
    public float autoBlockRange = 2f, autoBlockChance = 0.6f;
    // Passes : vitesse calculée selon la distance (le ballon est freiné par le sol).
    public float passArrivalSoft = 5f, passArrivalHard = 11f, passMaxSpeed = 34f;
    public float crossMinSpeed = 9f, crossMaxSpeed = 22f, crossMinLift = 5f, crossMaxLift = 8f;
    public float aerialChance = 0.7f, easyChaseRange = 5f;
    public float powerWindup = 0.35f;          // élan du Power Shot (secondes)
    public float handsTime = 5f, juggleTime = 1.4f, liftForward = 4.5f, liftHeight = 6.5f;
    public float controlRadius = 1.1f, protectTime = 0.8f;
}
