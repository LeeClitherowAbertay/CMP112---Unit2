using UnityEngine;

public class UIManager : MonoBehaviour
{

    public Canvas main_menu;
    public Canvas song_select;
    public Canvas rhythm_ui;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        song_select.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void _song_picked()
    {
        Debug.Log("Button");
    }

    public void _song_selected()
    {
        song_select.enabled = false;
        rhythm_ui.enabled = true;
    }

    public void _end_song(ScoreData score)
    {

    }

    public void _play()
    {
        main_menu.enabled = false;
        song_select.enabled = true;
    }
    public void _quit()
    {
        
    }
}
