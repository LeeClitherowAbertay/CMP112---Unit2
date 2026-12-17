using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RhythmUI : MonoBehaviour
{

    public Image background;
    public TextMeshProUGUI combo;
    public TextMeshProUGUI max_combo;
    public TextMeshProUGUI acuracy;

    public void _start_song(Song song)
    {
        background.sprite = song.background;
    }

    public void _update_score(ScoreData score)
    {
        acuracy.text = score.accuracy.ToString();

        if (score.is_perf_combo)
        {
            combo.text = "Combo: Perfect Combo!";
            max_combo.text = "Max Combo: Perfect Combo!";
        }
        else if (score.is_max_combo)
        {
            combo.text = "Combo: Max Combo!";
            max_combo.text = "Max Combo: Max Combo!";
        }
        else
        {
            combo.text = "Combo: " + score.combo.ToString();
            max_combo.text = "Max Combo: " + score.max_combo.ToString();
        }

        acuracy.text = (Mathf.Round(score.accuracy*100)/100).ToString() + "%";
    }
}
