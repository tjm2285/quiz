using System.Collections.Generic;
using UnityEngine;

public class StateMachine
{
    IState currentState;
    string currentState_name;
    Dictionary<string, IState> states;
    
    public StateMachine()
    {
        states = new Dictionary<string, IState>();
    }
    
    public void ChangeState(string newState_name, GameObject self)
    {
        IState newState = states[newState_name];
        if(newState == null)
        {
            return;
        }
        if (newState == currentState)
            return;
       
        if (currentState != null)
            currentState.Exit();
        
        currentState = newState;
        currentState_name = newState_name;

        currentState.Enter(self);
    }

    public void Update()
    {
        if (currentState != null) currentState.Execute();
    }
    //Extras
    public void addState(string name, IState state)
    {
        if (states.Count > 0)
        {
            if (states.ContainsKey(name))
            {
                return;
            }
        }
        states.Add(name, state);

    }
}