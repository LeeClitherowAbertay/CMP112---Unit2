using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Assemblies;
using UnityEngine.InputSystem;

public class RhythmManager : MonoBehaviour
{
    private int start_time;

    public Song song;

    public ScoreData current_score;
    private int combo = 0;

    private List<Song.Enemy> enemies_left = new List<Song.Enemy> { };

    private List<Song.Enemy> active_enemies = new List<Song.Enemy> { };

    private AnimatiblePlayerSprite player_animator;

    public GameObject enemy_pref;
    public GameObject player_pref;

    public int perf_window;
    public int good_window;
    public int miss_window;






    private void Start()
    {
    }
    private void Update()
    {
        for (int i = 0; i < enemies_left.Count; i++)
        {
            if (enemies_left[i].spawn_time < _get_time())
            {
                _spawn_enemy(i);
            }
        }

        if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.F) || Input.GetKeyDown(KeyCode.J) || Input.GetKeyDown(KeyCode.K))
        {
            List<int> keys = new List<int> { };
            if (Input.GetKeyDown(KeyCode.D))
            {
                keys.Add(0);
            }
            if (Input.GetKeyDown(KeyCode.F))
            {
                keys.Add(1);
            }
            if (Input.GetKeyDown(KeyCode.J))
            {
                keys.Add(2);
            }
            if (Input.GetKeyDown(KeyCode.K))
            {
                keys.Add(3);
            }

            _parry_attacks(keys);
        }
    }

    public void _start_song(Song new_song)
    {
        if (new_song == null)
        {
            return;
        }
        song = new_song;
        start_time = Mathf.FloorToInt(Time.time * 1000);

        for (int i = 0; i < song.enemies.Count; i++)
        {
            enemies_left.Add(song.enemies[i]);
        }

        GameObject player_obj = Instantiate(player_pref);
        player_animator = player_obj.GetComponent<AnimatiblePlayerSprite>();
        player_animator.player_type = song.player_type;
        player_obj.transform.position = song.player_pos;

    }

    private void _spawn_enemy(int enemy_index)
    {

        Debug.Log("Spawn");
        Debug.Log(Time.time);

        Song.Enemy enemy = new Song.Enemy { };


        GameObject enemy_animator = Instantiate(enemy_pref);
        enemy_animator.transform.position = song.enemy_pos;

        AnimatibleEnemySprite enemy_animator_script = enemy_animator.GetComponent<AnimatibleEnemySprite>();
        enemy_animator_script.enemy_type = song.enemy_types[enemies_left[enemy_index].enemy_type_index];
        enemy_animator_script.player_pos = song.player_pos;

        foreach (Song.Enemy.Attack attack in enemies_left[enemy_index].attacks)
        {
            enemy.attacks.Add(attack);
            enemy_animator_script.attacks_left.Add(attack);
        }


        enemy.spawn_time = enemies_left[enemy_index].spawn_time;
        enemy.enemy_type_index = enemies_left[enemy_index].enemy_type_index;
        active_enemies.Add(enemy);




        enemies_left.RemoveAt(enemy_index);
    }


    private void _parry_attacks(List<int> attack_indexes)
    {

        List<int> enemies_to_kill = new List<int> { };

        for (int i = 0; i < active_enemies.Count; i++)
        {
            int next_attack_index = _next_attack(active_enemies[i]);

            if (!attack_indexes.Contains(active_enemies[i].attacks[next_attack_index].attack_index))
            {
                Debug.Log("Incorrect_input");
                continue;
            }

            if (active_enemies[i].attacks[next_attack_index].time - miss_window < _get_time() && active_enemies[i].attacks[next_attack_index].time + miss_window > _get_time())
            {
                Debug.Log("Hit");
                Debug.Log(active_enemies[i].attacks[next_attack_index].time);

                if (active_enemies[i].attacks.Count - 1 == next_attack_index)
                {
                    enemies_to_kill.Add(i);
                }

                if (active_enemies[i].attacks[next_attack_index].time - perf_window < _get_time() && active_enemies[i].attacks[next_attack_index].time + perf_window > _get_time())
                {
                    Debug.Log("Perfect");
                    player_animator._start_parry(attack_indexes[i], false);
                }
                else if (active_enemies[i].attacks[next_attack_index].time - good_window < _get_time() && active_enemies[i].attacks[next_attack_index].time + good_window > _get_time())
                {
                    Debug.Log("Good");
                    player_animator._start_parry(attack_indexes[i], false);
                }
                else
                {
                    Debug.Log("Miss");
                    player_animator._start_parry(attack_indexes[i], true);
                }

                active_enemies[i].attacks.RemoveAt(next_attack_index);

            }
        }

        for (int i = 0; i < enemies_to_kill.Count; i++)
        {
            active_enemies.RemoveAt(enemies_to_kill[i]);
        }

    }

    private int _next_attack(Song.Enemy enemy)
    {

        int next_attack_index = 0;
        for (int i = 0; i < enemy.attacks.Count; i++)
        {
            if (enemy.attacks[i].time + miss_window > _get_time())
            {
                if (enemy.attacks[i].time < enemy.attacks[i].time)
                {
                    next_attack_index = i;
                }
            }
        }
        return next_attack_index;
    }

    private int _get_time()
    {
        return Mathf.FloorToInt(Time.time * 1000) - start_time;
    }
}
