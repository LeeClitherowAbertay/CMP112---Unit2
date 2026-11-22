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

    public string song_name;

    public PlayerType player;
    public List<EnemyType> enemy_types;
    public List<Enemy> enemies;

    public ScoreData score;
}
