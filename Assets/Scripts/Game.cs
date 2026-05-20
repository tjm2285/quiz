
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using Newtonsoft.Json;
public partial class Game : MonoBehaviour
{
    public GameObject _gameArea;
    
    private int currentRound = 0;
    private GameData _gameData;
    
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
       // _gameplayScene = GameObject.Instantiate( obj.Result);
       // _gameplayScene.transform.SetParent(_gamePlay.transform);
    }

    private void LoadGame(string levelName = null)
    {
        Addressables.LoadAssetAsync<GameObject>(levelName).Completed += OnLoadLevelDone;
    }

    private void OnLoadLevelDone(AsyncOperationHandle<GameObject> obj)
    {
        var level = new LevelFactory();
        var gamePrefab = level.BuildLevel(obj.Result, _gameData.Rounds[currentRound]);
     
        gamePrefab.transform.SetParent(_gameArea.transform, false);
        
    }
}