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

    private List<int> enemies_left = new List<int> { };

    private List<ActiveEnemy> active_enemies = new List<ActiveEnemy> { };

    public class Attack
    {
        public int time;
        public int attack_index;
        public bool hit;

        public Attack(int new_time, int new_attack_index)
        {
            time = new_time;
            attack_index = new_attack_index;
            hit = false;
        }
    }
    public class ActiveEnemy
    {
        public int enemy_type;
        public List<Attack> attacks;

        public ActiveEnemy(int new_enemy_type, List<Attack> new_attacks)
        {
            enemy_type = new_enemy_type;
            attacks = new_attacks;
        }
    }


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
            if (song.enemies[enemies_left[i]].spawn_time < _get_time())
            {
                _spawn_enemy(enemies_left[i]);
                enemies_left.RemoveAt(i);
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

        for (int enemy_index = 0; enemy_index < active_enemies.Count; enemy_index++)
        {
            int attacks_left = 0;
            for (int attack_index = 0; attack_index < active_enemies[enemy_index].attacks.Count; attack_index++)
            {
                if (active_enemies[enemy_index].attacks[attack_index].hit == false)
                {
                    if (active_enemies[enemy_index].attacks[attack_index].time + good_window < _get_time())
                    {
                        _hit(enemy_index, attack_index);
                        _miss();
                    }
                    else
                    {
                        attacks_left += 1;
                    }
                }
            }
            if (attacks_left == 0)
            {
                active_enemies.RemoveAt(enemy_index);
            }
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
        Debug.Log(_get_time());

        current_score = new ScoreData();

        for (int i = 0; i < song.enemies.Count; i++)
        {
            enemies_left.Add(i);
        }

        GameObject player_obj = Instantiate(player_pref);
        player_animator = player_obj.GetComponent<AnimatiblePlayerSprite>();
        player_animator.player_type = song.player_type;
        player_obj.transform.position = song.player_pos;

    }

    private void _spawn_enemy(int enemy_index)
    {

        Debug.Log("Spawn");
        Debug.Log(_get_time());

        Song.Enemy enemy = new Song.Enemy { };


        GameObject enemy_animator = Instantiate(enemy_pref);
        enemy_animator.transform.position = song.enemy_pos;

        AnimatibleEnemySprite enemy_animator_script = enemy_animator.GetComponent<AnimatibleEnemySprite>();
        enemy_animator_script.enemy_type = song.enemy_types[song.enemies[enemy_index].enemy_type_index];
        enemy_animator_script.player_pos = song.player_pos;
        enemy_animator_script.song_start_time = start_time;

        List<Attack> attacks = new List<Attack> { };

        for(int i = 0; i < song.enemies[enemy_index].attacks.Count; i++)
        {
            enemy_animator_script.attacks_left.Add(new AnimatibleEnemySprite.Attack(song.enemies[enemy_index].attacks[i].time, song.enemies[enemy_index].attacks[i].attack_index));
            attacks.Add(new Attack(song.enemies[enemy_index].attacks[i].time, song.enemies[enemy_index].attacks[i].attack_index));
        }

        active_enemies.Add(new ActiveEnemy(song.enemies[enemy_index].enemy_type_index, attacks));
    }


    private void _parry_attacks(List<int> attack_indexes)
    {

        for (int i = 0; i < active_enemies.Count; i++)
        {
            int next_attack_index = _next_attack(i);

            if (!attack_indexes.Contains(active_enemies[i].attacks[next_attack_index].attack_index))
            {
                Debug.Log("Incorrect_input");
                continue;
            }

            if (active_enemies[i].attacks[next_attack_index].time - miss_window < _get_time() && active_enemies[i].attacks[next_attack_index].time + miss_window > _get_time())
            {
                _hit(i, next_attack_index);

                if (active_enemies[i].attacks[next_attack_index].time - perf_window < _get_time() && active_enemies[i].attacks[next_attack_index].time + perf_window > _get_time())
                {
                    Debug.Log("Perfect");
                    player_animator._start_parry(attack_indexes[i], false);
                    _increase_combo();
                }
                else if (active_enemies[i].attacks[next_attack_index].time - good_window < _get_time() && active_enemies[i].attacks[next_attack_index].time + good_window > _get_time())
                {
                    Debug.Log("Good");
                    player_animator._start_parry(attack_indexes[i], false);
                    _increase_combo();
                }
                else
                {
                    _miss();
                }
            }
        }
    }

    private int _next_attack(int enemy_index)
    {
        bool has_prev = false;
        int next_attack_index = 0;
        for (int i = 0; i < active_enemies[enemy_index].attacks.Count; i++)
        {
            if (active_enemies[enemy_index].attacks[i].hit == false)
            { 
                if (active_enemies[enemy_index].attacks[i].time + miss_window > _get_time())
                {
                    if (has_prev == false)
                    {
                        has_prev = true;
                        next_attack_index = i;
                    }
                    else if (active_enemies[enemy_index].attacks[i].time < active_enemies[enemy_index].attacks[next_attack_index].time)
                    {
                        next_attack_index = i;
                    }
                }
            }
        }
        return next_attack_index;
    }



    private void _hit(int enemy_index, int attack_index)
    {
        Debug.Log("Hit");
        Debug.Log(_get_time());
        active_enemies[enemy_index].attacks[attack_index].hit = true;
    }

    private void _miss()
    {
        Debug.Log("Miss");
        player_animator._start_parry(0, true);
        combo = 0;
    }

    private void _increase_combo()
    {
        combo += 1;
        if (combo > current_score.max_combo)
        {
            current_score.max_combo = combo;
        }
    }

    private int _get_time()
    {
        return Mathf.FloorToInt(Time.time * 1000) - start_time;
    }
}
