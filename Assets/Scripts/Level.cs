using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Level : MonoBehaviour
{
    public TMPro.TMP_Text question;
    public TMPro.TMP_Text targetLetter;
    public GameObject[] buttons;
    
    private string correctAnswer;
    private int tries = 0;
    public void Initilize(RoundData data)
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

    private void ValidateAnswer(string buttonValue)
    {
        tries++;
        if (correctAnswer == buttonValue)
        {
            //good job
            Debug.Log("Correct");
            DoCorrectAnwser();
        }
        else
        {
            //try again
            Debug.Log("InCorrect");
            DoIncorrectAnswer();
        }
    }

    private void DoIncorrectAnswer()
    {
        throw new NotImplementedException();
    }

    private void DoCorrectAnwser()
    {
        throw new NotImplementedException();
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
