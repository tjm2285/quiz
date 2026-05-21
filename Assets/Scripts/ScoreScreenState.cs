using UnityEngine;

public class ScoreScreenState : IState
{
    //Unit owner;

    //public GameState(Unit owner) { this.owner = owner; }

    public void Enter()
    {
        Debug.Log("entering test state");
    }

    public void Enter(GameObject self)
    {
        Debug.Log("entering test state");
    }

    public void Execute()
    {
        Debug.Log("updating test state");
    }

    public void Exit()
    {
        Debug.Log("exiting test state");
    }
}