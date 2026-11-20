using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Assemblies;

public class RhythmManager : MonoBehaviour
{
    int start_time;
    int time = 0;

    public Song song;

    public ScoreData current_score;
    private int combo;

    List<Song.Enemy> enemies_left;
    List<GameObject> active_enemies;

    public GameObject enemy_pref;
    public GameObject player_pref;

    private void Start()
    {
        _start_song();
    }
    private void Update()
    {
        time = Mathf.FloorToInt(Time.time * 1000) - start_time;
        for(int i = 0; i < enemies_left.Count; i++)
        {
            if (enemies_left[i].spawn_time > time)
            {
                _spawn_enemy(i);
            }
                
        }
    }

    void _start_song()
    {
        if(song == null)
        {
            return;
        }
        start_time = Mathf.FloorToInt(Time.time * 1000);
        enemies_left = song.enemies;
    }

    void _spawn_enemy(int enemy_index)
    {
        GameObject enemy = Instantiate(enemy_pref);
        active_enemies.Add(enemy);
        AnimatibleEnemySprite enemy_animator = enemy.GetComponent<AnimatibleEnemySprite>();
        enemy_animator.enemy_type = song.enemy_types[enemies_left[enemy_index].enemy_type_index];
        enemy_animator._start_idle();

        enemies_left.RemoveAt(enemy_index);
    }
}
