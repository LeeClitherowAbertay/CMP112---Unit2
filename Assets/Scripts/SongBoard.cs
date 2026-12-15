using UnityEngine;

public class SongBoard : MonoBehaviour
{
    public UIManager uim;
    public Song song;
    public RhythmManager rm;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void start_song()
    {
        if(song == null)
        {
            return;
        }
        uim._song_selected();
        rm._start_song(song);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
