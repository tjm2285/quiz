using System;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

public class ScoreScreenState : IState
{
    private GameObject  _gameArea;
    private GameObject  _levelPrefab;
    public delegate void ReplayHandler();
    public event ReplayHandler ReplayEvent;
    public void Enter(GameObject self)
    {
        _gameArea = self;
        Addressables.LoadAssetAsync<GameObject>("ScoreScreen").Completed += OnLoadLevelDone;
    }
    private void OnLoadLevelDone(AsyncOperationHandle<GameObject> obj)
    {
        _levelPrefab = GameObject.Instantiate(obj.Result, _gameArea.transform, false);
        _levelPrefab.GetComponent<ScoreScreen>().correctAnswer.text = String.Format("Correct Answers : {0}", ScoreData.CorrectAnswers.ToString());
        _levelPrefab.GetComponent<ScoreScreen>().incorrectAnswer.text = String.Format("Incorrect Answers : {0}", ScoreData.IncorrectAnswers.ToString());
        _levelPrefab.GetComponent<ScoreScreen>().replayButton.GetComponent<ReplayButton>().ReplayButtonPressedChanged += DoReplay;
        //_levelPrefab.GetComponent<Level>().LevelCompletedEvent += TransitonLevel;
    }

    private void DoReplay()
    {
        _levelPrefab.GetComponent<ScoreScreen>().replayButton.GetComponent<ReplayButton>().ReplayButtonPressedChanged -= DoReplay;
        ReplayEvent?.Invoke();
    }

    public void Execute()
    {
        
    }

    public void Exit()
    {
        GameObject.Destroy(_levelPrefab);
        
    }
}