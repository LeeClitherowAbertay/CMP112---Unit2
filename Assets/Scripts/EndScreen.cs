using TMPro;
using UnityEngine;
using static EnemyType.Attack;

public class EndScreen : MonoBehaviour
{
    public TextMeshProUGUI score_symbol;
    public TextMeshProUGUI acuracy;
    public TextMeshProUGUI max_combo;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void _set_screen(ScoreData score)
    {
        if(score.accuracy >= 100)
        {
            score_symbol.text = "SS";
        }
        else if(score.accuracy >= 95)
        {
            score_symbol.text = "S";
        }
        else if (score.accuracy >= 90)
        {
            score_symbol.text = "A";
        }
        else if (score.accuracy >= 80)
        {
            score_symbol.text = "B";
        }
        else if (score.accuracy >= 60)
        {
            score_symbol.text = "C";
        }
        else if (score.accuracy >= 40)
        {
            score_symbol.text = "D";
        }
        else
        {
            score_symbol.text = "F";
        }

        if (score.is_perf_combo)
        {
            max_combo.text = "Max Combo: Perfect Combo!";
        }
        else if (score.is_max_combo)
        {
            max_combo.text = "Max Combo: Max Combo!";
        }
        else
        {
            max_combo.text = "Max Combo: " + score.max_combo.ToString();
        }

        acuracy.text = ((float)((int)(score.accuracy * 100) / 100)).ToString() + "%";
    }

}
