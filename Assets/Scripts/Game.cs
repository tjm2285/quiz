
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using Newtonsoft.Json;
public class Game : MonoBehaviour
{
    public GameObject _gameArea;
   
    GameState _gameState;
    ScoreScreenState _scoreState;
    StateMachine stateMachine = new StateMachine();
    void Start()
    {
        _gameState = new GameState();
        _gameState.GameCompletedEvent += TransToScore;
        stateMachine.addState("GameState", _gameState);
        
        _scoreState = new ScoreScreenState();
        _scoreState.ReplayEvent += TransToGame;
        stateMachine.addState("ScoreScreenState", _scoreState);
        
        stateMachine.ChangeState("GameState", _gameArea);
    }

    private void TransToScore()
    {
        _gameState.GameCompletedEvent -= TransToScore;
        _scoreState.ReplayEvent += TransToGame;
        stateMachine.ChangeState("ScoreScreenState", _gameArea);
    }
    private void TransToGame()
    {
        _scoreState.ReplayEvent -= TransToGame;
        _gameState.GameCompletedEvent += TransToScore;
        stateMachine.ChangeState("GameState", _gameArea);
    }
    void Update()
    {
        stateMachine.Update();
    }
}