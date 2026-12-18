using System;
using System.Collections.Generic;
using UnityEngine;


[Serializable]
public class EnemyType
{

    public string enemy_name;

    public float frames_per_second;

    public List<Sprite> idle_animation;

    [Serializable]
    public class Attack
    {
        public int anim_offset;
        public int combo_timout;
        public float pos_offset;

        [Serializable]
        public class Combo
        {
            public List<Sprite> animation;
        }
        public List<Combo> combos;
    }
    public List<Attack> attacks;
}
