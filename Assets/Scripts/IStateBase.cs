using UnityEngine;

public interface IState
{
    public void Enter(GameObject self);
    public void Execute();
    public void Exit();
}
