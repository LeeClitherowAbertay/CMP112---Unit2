using System;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements;


[Serializable]
public class ScoreData
{
    public int score;
    public int max_combo;
    public int accuracy;

    public void _higher_score(ScoreData new_score)
    {
        if(score < new_score.score)
        {
            score = new_score.score;
        }
        if (max_combo < new_score.max_combo)
        {
            max_combo = new_score.max_combo;
        }
        if (accuracy < new_score.accuracy)
        {
            accuracy = new_score.accuracy;
        }
    }
}
