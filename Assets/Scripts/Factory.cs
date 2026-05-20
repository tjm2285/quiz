using UnityEngine;
public abstract class Factory : MonoBehaviour
{
    private string _gameType;
    public abstract GameObject BuildLevel(string levelName, RoundData data);
}
