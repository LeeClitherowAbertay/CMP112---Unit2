using UnityEngine;

public class UIManager : MonoBehaviour
{

    public Canvas main_menu;
    public Canvas song_select;
    public Canvas rhythm_ui;
    public Canvas end_screen;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        song_select.enabled = false;
        rhythm_ui.enabled = false;
        end_screen.enabled = false;
}

    public void _song_selected(Song song)
    {
        song_select.enabled = false;
        rhythm_ui.enabled = true;
        rhythm_ui.GetComponent<RhythmUI>()._start_song(song);
    }

    public void _end_song(ScoreData score)
    {
        rhythm_ui.enabled = false;
        end_screen.enabled = true;
        end_screen.GetComponent<EndScreen>()._set_screen(score);
    }

    public void _update_score(ScoreData score)
    {
        RhythmUI ru = rhythm_ui.GetComponent<RhythmUI>();
        ru._update_score(score);
    }

    public void _show_menu(Canvas canvas)
    {
        canvas.enabled = true;
    }
    public void _hide_menu(Canvas canvas)
    {
        canvas.enabled = false;
    }

    public void _quit()
    {
        Application.Quit();
    }
}
