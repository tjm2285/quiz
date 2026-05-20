using UnityEngine;
public class LevelFactory : Factory
{
    private string _gameType;
    public override GameObject BuildLevel(string levelName, RoundData data)
    {
        _gameType = levelName;
        var level = new GameObject();

        return level;
    }
}
