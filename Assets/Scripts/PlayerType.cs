using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class PlayerType
{

    public int frames_per_second;

    public List<Sprite> idle_animation;

    [Serializable]
    public class Parry
    {
        public List<Sprite> parry_animation;
        public List<Sprite> hit_animation;
    }

    public List<Parry> parries;
}
