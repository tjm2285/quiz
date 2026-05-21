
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
    //entry point sets up known states. enters game state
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

    //when game state invokes game complete event this method is used to change state to load the score screen
    private void TransToScore()
    {
        _gameState.GameCompletedEvent -= TransToScore;
        _scoreState.ReplayEvent += TransToGame;
        stateMachine.ChangeState("ScoreScreenState", _gameArea);
    }
    //when score screen state replay button is pressed this method is used to change state to load the game state again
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