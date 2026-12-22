using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Assemblies;
using UnityEngine.InputSystem;

public class RhythmManager : MonoBehaviour
{

    public UIManager UI_manager;

    private AudioSource audio_source;

    private int start_time;

    private bool rhythm_playing;

    private Song song;

    private ScoreData current_score;
    private int total_attacks_completed;
    private float raw_acruacy;

    private List<int> enemies_left = new List<int> { };

    private List<ActiveEnemy> active_enemies = new List<ActiveEnemy> { };

    private List<GameObject> active_animators = new List<GameObject> { };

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
        rhythm_playing = false;
        audio_source = gameObject.GetComponent<AudioSource>();
    }

    private void Update()
    {

        if (!rhythm_playing)
        {
            return;
        }

        for (int i = 0; i < enemies_left.Count; i++)
        {
            if (song.enemies[enemies_left[i]].spawn_time <= _get_time())
            {
                _spawn_enemy(enemies_left[i]);
                enemies_left.RemoveAt(i);
                Debug.Log(Time.time);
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
                    if (active_enemies[enemy_index].attacks[attack_index].time + good_window <= _get_time())
                    {
                        _hit(enemy_index, attack_index);
                        _miss(active_enemies[enemy_index].attacks[attack_index].attack_index);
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

        if (rhythm_playing)
        {
            if (_get_time() >= song.duration_in_seconds * 1000)
            {
                _end_song();
            }
        }

    }

    public void _start_song(Song new_song)
    {

        Debug.Log(Time.time);
        if (new_song == null)
        {
            return;
        }
        rhythm_playing = true;
        song = new_song;
        start_time = Mathf.FloorToInt(Time.time * 1000) + song.start_deley_mills;
        Debug.Log(_get_time());

        current_score = new ScoreData();
        UI_manager._update_score(current_score);


        for (int i = 0; i < song.enemies.Count; i++)
        {
            enemies_left.Add(i);
        }

        GameObject player_obj = Instantiate(player_pref);
        player_animator = player_obj.GetComponent<AnimatiblePlayerSprite>();
        player_animator.player_type = song.player_type;
        player_obj.transform.position = song.player_pos;
        active_animators.Add(player_obj);

        Invoke("_play_song", (float)song.start_deley_mills / 1000);
    }

    public void _end_song()
    {
        Debug.Log(_get_time());
        rhythm_playing = false;
        for(int i = 0; i < active_animators.Count; i++)
        {
            if (active_animators[i] != null)
            {
                Destroy(active_animators[i]);
            }
        }
        enemies_left.Clear();
        active_animators.Clear();
        active_enemies.Clear();
        audio_source.Stop();

        song.score.attempts += 1;

        if(song.score.accuracy < current_score.accuracy)
        {
            song.score.accuracy = current_score.accuracy;
        }
        if (song.score.max_combo < current_score.max_combo)
        {
            song.score.max_combo = current_score.max_combo;
        }
        if (song.score.score < current_score.score)
        {
            song.score.score = current_score.score;
        }



        UI_manager._end_song(current_score);
    }

    private void _play_song()
    {
        audio_source.PlayOneShot(song.song);
    }

    private void _spawn_enemy(int enemy_index)
    {

        Debug.Log("Spawn");
        Debug.Log(_get_time());

        Song.Enemy enemy = new Song.Enemy { };


        GameObject enemy_animator = Instantiate(enemy_pref);
        enemy_animator.transform.position = song.enemy_pos;
        active_animators.Add(enemy_animator);

        AnimatibleEnemySprite enemy_animator_script = enemy_animator.GetComponent<AnimatibleEnemySprite>();
        enemy_animator_script.enemy_type = song.enemy_types[song.enemies[enemy_index].enemy_type_index];
        enemy_animator_script.player_pos = song.player_pos;
        enemy_animator_script.default_pos = song.enemy_pos;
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

            if (active_enemies[i].attacks[next_attack_index].time - miss_window <= _get_time() && active_enemies[i].attacks[next_attack_index].time + miss_window >= _get_time())
            {
                _hit(i, next_attack_index);

                if (active_enemies[i].attacks[next_attack_index].time - perf_window <= _get_time() && active_enemies[i].attacks[next_attack_index].time + perf_window >= _get_time())
                {
                    Debug.Log("Perfect");
                    player_animator._start_parry(active_enemies[i].attacks[next_attack_index].attack_index, false);
                    _hit_score(true);
                }
                else if (active_enemies[i].attacks[next_attack_index].time - good_window <= _get_time() && active_enemies[i].attacks[next_attack_index].time + good_window >= _get_time())
                {
                    Debug.Log("Good");
                    player_animator._start_parry(active_enemies[i].attacks[next_attack_index].attack_index, false);
                    _hit_score(false);
                }
                else
                {
                    _miss(active_enemies[i].attacks[next_attack_index].attack_index);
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
                if (active_enemies[enemy_index].attacks[i].time + miss_window >= _get_time())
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

    private void _miss(int attack_index)
    {
        Debug.Log("Miss");
        player_animator._start_parry(attack_index, true);
        current_score.combo = 0;
        current_score.is_max_combo = false;
        current_score.is_perf_combo = false;
        total_attacks_completed += 1;

        current_score.accuracy = (raw_acruacy / total_attacks_completed) * 100;

        UI_manager._update_score(current_score);
    }

    private void _hit_score(bool perf)
    {
        total_attacks_completed += 1;
        current_score.combo += 1;
        if (current_score.combo > current_score.max_combo)
        {
            current_score.max_combo = current_score.combo;
        }
        if (perf)
        {
            raw_acruacy += 1;
        }
        else 
        {
            raw_acruacy += (float)0.75;
            current_score.is_perf_combo = false;
        }

        current_score.accuracy = (raw_acruacy / total_attacks_completed) * 100;
        
        UI_manager._update_score(current_score);
    }

    

    private int _get_time()
    {
        return Mathf.FloorToInt(Time.time * 1000) - start_time;
    }
}
