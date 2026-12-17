using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SongBoard : MonoBehaviour
{
    public UIManager uim;
    public Song song;
    public RhythmManager rm;
    public GameObject name_box;
    public GameObject icon_panel;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(song == null)
        {
            Debug.Log("NoSong");
            Destroy(gameObject);
            return;
        }
        name_box.GetComponent<TextMeshProUGUI>().text = song.song_name;
        if (song.icon)
        {
            icon_panel.GetComponent<Image>().sprite = song.icon;
        }
    }
    public void start_song()
    {
        if(song == null)
        {
            return;
        }
        uim._song_selected(song);
        rm._start_song(song);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
