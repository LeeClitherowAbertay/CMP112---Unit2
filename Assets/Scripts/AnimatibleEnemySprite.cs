using System;
using System.Collections.Generic;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using Random = UnityEngine.Random;

public class AnimatibleEnemySprite : MonoBehaviour
{
    public Vector2 player_pos = new Vector2(0,0);
    public Vector2 default_pos = new Vector2(0, 0);

    public EnemyType enemy_type;

    public List<Attack> attacks_left = new List<Attack> { };

    [Serializable]
    public class Attack
    {
        public int time;
        public int attack_index;

        public Attack(int new_time, int new_attack_index)
        {
            time = new_time;
            attack_index = new_attack_index;
        }
    }

    int current_attack_index = 0;

    private int next_attack_index = 0;
    private int next_attack_time = 0;

    int combo = 0;

    int frame = 0;

    float start_time = 0;
    public int song_start_time = 0;

    bool is_idle = true;

    bool is_dead = false;

    SpriteRenderer sr;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sr = gameObject.GetComponent<SpriteRenderer>();
        if (sr == null)
        {
            Destroy(gameObject);
            return;
        }
        default_pos = transform.position;
        _start_idle();
        _set_next_attack();
    }

    // Update is called once per frame
    void Update()
    {

        if (is_dead)
        {
            return;
        }

        if(next_attack_time <= _get_time_mills())
        {
            if (attacks_left.Count > 0)
            {
                _start_attack(attacks_left[next_attack_index].attack_index);
                attacks_left.RemoveAt(next_attack_index);
                _set_next_attack();
            }
        }

        if (is_idle)
        {
            frame = (Mathf.FloorToInt((Time.time - start_time) * enemy_type.frames_per_second)%enemy_type.idle_animation.Count);

            sr.sprite = enemy_type.idle_animation[frame];
        }
        else
        {
            frame = Mathf.FloorToInt((Time.time - start_time) * enemy_type.frames_per_second);
            if (frame > enemy_type.attacks[current_attack_index].combos[combo].animation.Count - 1)
            {
                frame = enemy_type.attacks[current_attack_index].combos[combo].animation.Count - 1;
            }

            sr.sprite = enemy_type.attacks[current_attack_index].combos[combo].animation[frame];
            if(_get_time_mills() - _get_time_mills(start_time) >= enemy_type.attacks[current_attack_index].combo_timout)
            {

                if (attacks_left.Count > 0)
                {
                    _start_idle();
                }
                else
                {
                    _end();
                }
            }
        }
    }

    private void _start_attack(int attack_index)
    {
        Debug.Log("attack_started");
        Debug.Log(_get_time_mills());
        Debug.Log(Time.time);

        frame = 0;
        start_time = Time.time;

        if (is_idle || attack_index != current_attack_index)
        {
            transform.position = new Vector2(player_pos.x+enemy_type.attacks[attack_index].pos_offset, default_pos.y);
            current_attack_index = attack_index;
            combo = 0;
        }
        else
        {
            combo += 1;
            if (combo > enemy_type.attacks[current_attack_index].combos.Count - 1)
            {
                combo = 0;
            }
        }

        is_idle = false;
    }

    private void _start_idle()
    {
        frame = 0;
        start_time = Time.time;
        is_idle = true;
        gameObject.transform.position = default_pos;
    }
    private void _end()
    {
        Debug.Log("Kill Enemy");
        Debug.Log(_get_time_mills());
        gameObject.GetComponent<Rigidbody2D>().gravityScale = 3;
        gameObject.GetComponent<Rigidbody2D>().AddForce(new Vector2(Random.Range(40.0f, 80.0f), Random.Range(40.0f, 80.0f)),ForceMode2D.Impulse);
        Destroy(gameObject,5);
        is_dead = true;
    }

    private void _set_next_attack()
    {
        Attack next_attack = new Attack(0,0);
        int next_index = 0;
        for (int i = 0; i < attacks_left.Count; i++)
        {
            if(i == 0)
            {
                next_attack = attacks_left[i];
                continue;
            }
            if (attacks_left[i].time < next_attack.time)
            {
                next_attack = attacks_left[i];
                next_index = i;
            }
        }
        next_attack_time = next_attack.time + enemy_type.attacks[next_attack.attack_index].anim_offset;
        next_attack_index = next_index;
    }

    private int _get_time_mills()
    {
        return Mathf.FloorToInt(Time.time * 1000) - song_start_time;
    }
    private int _get_time_mills(float value)
    {
        return Mathf.FloorToInt(value * 1000) - song_start_time;
    }

}
