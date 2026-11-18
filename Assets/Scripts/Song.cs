using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "Data", menuName = "ScriptableObjects/Song", order = 1)]
public class Song : ScriptableObject
{
    [Serializable]
    public class Enemy
    {
        [Serializable]
        public class Action
        {
            public int time;
            public int action;
        }

        public int spawn_time;
        public EnemyType enemy_type;
        public List<Action> actions;
    }

    public string song_name;
}
