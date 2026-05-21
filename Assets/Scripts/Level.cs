using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.AddressableAssets.HostingServices;
using UnityEngine;

public class Level : MonoBehaviour
{
    public TMPro.TMP_Text question;
    public TMPro.TMP_Text targetLetter;
    public TMPro.TMP_Text feedbackText;
    public GameObject[] buttons;
    
    private string correctAnswer;
    private int tries = 0;
    private bool inFeedback = false;
    
    public delegate void LevelCompleteHandler();
    public event LevelCompleteHandler LevelCompletedEvent;    
    
    public void Initilize(RoundData data)
    {
       
        PopulateLevel(data);
    }

    public void PopulateLevel(RoundData data)
    {
        question.text = data.Question;
        targetLetter.text = data.TargetLetter;
        correctAnswer = data.Answer;
        List<String> answers = new List<string>();
        answers.Add(data.Answer);
        foreach (string s in data.Distractors)
        {
            answers.Add(s);
        }
        
        Shuffle(answers);
        for (int i = 0; i < buttons.Length; i++)
        {
            buttons[i].GetComponent<SimpleButton>().SetText(answers[i]);
            buttons[i].GetComponent<SimpleButton>().SimpleButtonPressedChanged += ValidateAnswer;
        }
    }
    private void ValidateAnswer(SimpleButton button,  string buttonValue)
    {
        if (inFeedback) return;
        tries++;
        inFeedback = true;
        if (correctAnswer == buttonValue)
        {
            ScoreData.CorrectAnswers++;
            //good job
            button.SetColors(Color.green);
            SetFeedbackText( "That's Correct: Good Job", Color.green);
            StartCoroutine(EndLevel());
        }
        else
        {
            ScoreData.IncorrectAnswers++;
            //try again
            button.SetColors(Color.red);
            SetFeedbackText("Sorry that's incorrect: Try Again", Color.red);
            ResetLevel();
        }
    }

    IEnumerator EndLevel()
    {
        for (int i = 0; i < buttons.Length; i++)
        {
            buttons[i].GetComponent<SimpleButton>().SimpleButtonPressedChanged -= ValidateAnswer;
        }
        
        yield return new WaitForSeconds(1);
        LevelCompletedEvent?.Invoke();
        SetFeedbackText("--------", Color.white);
        foreach (var button in buttons)
        {
            button.GetComponent<SimpleButton>().SetColors(Color.white);
        }
        inFeedback = false;
    }

    private void ResetLevel()
    {
        StartCoroutine(WaitForCamera());
    }
    IEnumerator WaitForCamera()
    {
        yield return new WaitForSeconds(1);
        SetFeedbackText("--------", Color.white);
        foreach (var button in buttons)
        {
            button.GetComponent<SimpleButton>().SetColors(Color.white);
        }

        inFeedback = false;
    }
    private void SetFeedbackText(string text, Color color)
    {
        feedbackText.text = text;
        feedbackText.color = color;
    }

    public static void Shuffle<T>(IList<T> ts) {
        var count = ts.Count;
        var last = count - 1;
        for (var i = 0; i < last; ++i) {
            var r = UnityEngine.Random.Range(i, count);
            var tmp = ts[i];
            ts[i] = ts[r];
            ts[r] = tmp;
        }
    }
}
