public class Score
{
    public int Blue { get; private set; }
    public int Red { get; private set; }
    public void Goal(int team) { if (team == 0) Blue++; else Red++; }
}
