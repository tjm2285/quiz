using System.Runtime.InteropServices.WindowsRuntime;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

public class GameState : IState
{
    //Unit owner;

    //public GameState(Unit owner) { this.owner = owner; }
    private int _currentRound = 0;
    private GameData _gameData;
    private GameObject  _levelPrefab;
    private GameObject  _gameArea;
    private bool _isExecuting = false;
    
    public delegate void GameCompleteHandler();
    public event GameCompleteHandler GameCompletedEvent;
    public void Enter(GameObject self)
    {
        ScoreData.CorrectAnswers = 0;
        ScoreData.IncorrectAnswers = 0;
        _gameArea = self;
    }
    public void Execute()
    {
        if(_isExecuting)return;
        _isExecuting = true;
        
        StartGame("quiz1");
    }
    //loads game data
    private void StartGame(string levelName)
    {
        Addressables.LoadAssetAsync<TextAsset>(levelName).Completed += OnLoadDone;
    }
    private void OnLoadDone(AsyncOperationHandle<TextAsset> handle )
    {
        if (handle.Status == AsyncOperationStatus.Succeeded)
        {
            string rawJson = handle.Result.text;
            
            _gameData = JsonConvert.DeserializeObject<GameData>(rawJson);
            LoadGame(_gameData.gameType);
            
            Addressables.Release(handle);
        }
    
    }
    private void LoadGame(string levelName = null)
    {
        Addressables.LoadAssetAsync<GameObject>(levelName).Completed += OnLoadLevelDone;
    }

    //builds level after loading prefab
    private void OnLoadLevelDone(AsyncOperationHandle<GameObject> obj)
    {
        var level = new LevelFactory();
        _levelPrefab = level.BuildLevel(obj.Result, _gameData.Rounds[_currentRound]);
        _levelPrefab.transform.SetParent(_gameArea.transform, false);
        _levelPrefab.GetComponent<Level>().LevelCompletedEvent += TransitonLevel;
    }

    //decides if games is complete or if there are more rounds to play
    private void TransitonLevel()
    {
        if (_currentRound >= _gameData.Rounds.Length - 1)
        {
            _levelPrefab.GetComponent<Level>().LevelCompletedEvent -= TransitonLevel;
            GameCompletedEvent?.Invoke();
        }
        else
        {
            _currentRound++;
            _levelPrefab.GetComponent<Level>().PopulateLevel(_gameData.Rounds[_currentRound]);
        }
    }
    public void Exit()
    {
        _currentRound = 0;
        _isExecuting = false;
       
       GameObject.Destroy(_levelPrefab);
    }
}