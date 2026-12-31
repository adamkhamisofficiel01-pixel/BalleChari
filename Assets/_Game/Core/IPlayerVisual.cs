public enum TrickKind { Juggle, Lift }
public enum AerialKind { Header, Volley, Bicycle }

// Point d'accroche de la présentation : stickers aujourd'hui, rigs Humanoid et tissus demain.
public interface IPlayerVisual { void Aerial(AerialKind kind); void PowerShot(float windup); void Trick(TrickKind kind); }
