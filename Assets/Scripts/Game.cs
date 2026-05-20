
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
            LoadGame();
           // string updatedJson = JsonUtility.ToJson(data, true); 
           // Debug.Log("Serialized JSON: " + updatedJson);

            
            Addressables.Release(handle);
        }
       // _gameplayScene = GameObject.Instantiate( obj.Result);
       // _gameplayScene.transform.SetParent(_gamePlay.transform);
    }

    private void LoadGame()
    {
        var level = new LevelFactory();
        var gamePrefab = level.BuildLevel(_gameData.gameType, _gameData.Rounds[currentRound]);
    }
}