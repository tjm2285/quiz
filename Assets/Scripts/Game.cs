
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using Newtonsoft.Json;
public partial class Game : MonoBehaviour
{
    public GameObject _gameArea;
    
    private int _currentRound = 0;
    private GameData _gameData;
    private GameObject  _levelPrefab;
    void Start()
    {
        StartGame("quiz1");
    }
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

    private void OnLoadLevelDone(AsyncOperationHandle<GameObject> obj)
    {
        var level = new LevelFactory();
        _levelPrefab = level.BuildLevel(obj.Result, _gameData.Rounds[_currentRound]);
        _levelPrefab.transform.SetParent(_gameArea.transform, false);
        _levelPrefab.GetComponent<Level>().LevelCompletedEvent += TransitonLevel;
    }

    private void TransitonLevel()
    {
        if (_currentRound > _gameData.Rounds.Length - 1)
        {
            //move to endscreen
        }
        else
        {
            _currentRound++;
            _levelPrefab.GetComponent<Level>().PopulateLevel(_gameData.Rounds[_currentRound]);
        }
    }
}