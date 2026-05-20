using Newtonsoft.Json;

[System.Serializable]
public class GameData
{
   // [JsonProperty("game_type")]
  //  public string gameTypePrefabName;
   // [JsonProperty("game_rounds")]
   // public RoundData[] Rounds;
    
    
    
    [JsonProperty("gameTypePrefabName")]
    public string gameType { get; set; }
  
    [JsonProperty("rounds")]
    public RoundData[] Rounds { get; set; }
  
   
}

public class RoundData
{
    [JsonProperty("targetLetter")]
    public string TargetLetter;
    [JsonProperty("question")]
    public string Question;
    [JsonProperty("answer")]
    public string Answer;
    [JsonProperty("distractors")]
    public string[] Distractors;
}