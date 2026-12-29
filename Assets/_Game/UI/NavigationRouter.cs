using System.Collections.Generic;

public class NavigationRouter
{
    readonly Stack<GameFlowState> history = new Stack<GameFlowState>();
    public GameFlowState Current { get; private set; } = GameFlowState.Home;
    public void Go(GameFlowState next) { history.Push(Current); Current = next; }
    public void Back() => Current = history.Count > 0 ? history.Pop() : GameFlowState.Home;
    public void Reset() { history.Clear(); Current = GameFlowState.Home; }
}
