
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using Newtonsoft.Json;
public class Game : MonoBehaviour
{
    public GameObject _gameArea;
   
    GameState _gameState;
    StateMachine stateMachine = new StateMachine();
    void Start()
    {
        _gameState = new GameState();
        _gameState.GameCompletedEvent += TransToScore;
        stateMachine.addState("GameState", _gameState);
        stateMachine.addState("ScoreScreenState", new ScoreScreenState());
        stateMachine.ChangeState("GameState", _gameArea);
    }

    private void TransToScore()
    {
        _gameState.GameCompletedEvent -= TransToScore;
        stateMachine.ChangeState("ScoreScreenState", _gameArea);
    }

    void Update()
    {
        stateMachine.Update();
    }
}