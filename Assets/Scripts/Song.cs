using System;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "Data", menuName = "ScriptableObjects/Song", order = 1)]
public class Song : ScriptableObject
{
    [Serializable]
    public class Enemy
    {
        [Serializable]
        public class Attack
        {

            public int time;
            public int attack_index;
            
        }

        public int spawn_time;

        public int enemy_type_index;
        public List<Attack> attacks = new List<Attack> { };

    }

    public Sprite icon;
    public Sprite background;

    public string song_name;

    public AudioClip song;
    public float duration_in_seconds;
    public int start_deley_mills;

    public PlayerType player_type;
    public Vector2 player_pos;
    public List<EnemyType> enemy_types;
    public List<Enemy> enemies;
    public Vector2 enemy_pos;

    public ScoreData score;
}
