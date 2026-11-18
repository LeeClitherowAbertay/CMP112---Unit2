using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;


[CreateAssetMenu(fileName = "Data", menuName = "ScriptableObjects/EnemyType", order = 1)]
public class EnemyType : ScriptableObject
{

    public string enemy_name;

    [Serializable]
    public class Action
    {
        public int time_offset;
        public AnimationClip animation;
    }
    public List<Action> actions = new List<Action>();
}
