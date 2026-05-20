using UnityEngine;
public abstract class Factory : MonoBehaviour
{
    private string _gameType;
    public abstract GameObject BuildLevel(GameObject level, RoundData data);
}
