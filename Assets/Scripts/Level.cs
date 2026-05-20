using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Level : MonoBehaviour
{
    public TMPro.TMP_Text question;
    public GameObject[] buttons;
    // Start is called before the first frame update
    public void Initilize(RoundData data)
    {
        question.text = data.Question;
        List<String> answers = new List<string>();
        answers.Add(data.Answer);
        foreach (string s in data.Distractors)
        {
            answers.Add(s);
        }
        
        Shuffle(answers);
        for (int i = 0; i < buttons.Length; i++)
        {
            Debug.Log(answers[i]);
            buttons[i].GetComponent<SimpleButton>().SetText(answers[i]);
        }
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
