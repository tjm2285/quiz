using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

public class LevelFactory : Factory
{
    private string _gameType;
    public override GameObject BuildLevel(GameObject level, RoundData data)
    {   
       var newLevel = GameObject.Instantiate( level);
        newLevel.GetComponent<Level>().Initilize(data);
        return newLevel;
    }

   
}
