using System;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements;


[Serializable]
public class ScoreData
{

    public int score;
    public int combo;
    public int max_combo;
    public bool is_max_combo;
    public bool is_perf_combo;
    public float accuracy;
    public bool song_complete;
    public int attempts;

    public ScoreData()
    {
        score = 0;
        combo = 0;
        max_combo = 0;
        is_max_combo = true;
        is_perf_combo = true;
        accuracy = 100;
        song_complete = false;
        attempts = 0;
    }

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
