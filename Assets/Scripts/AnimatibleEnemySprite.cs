using System.Collections.Generic;
using UnityEngine;

public class AnimatibleEnemySprite : MonoBehaviour
{
    public EnemyType enemy_type;

    public List<Sprite> sprite_list;
    int frame = 0;
    SpriteRenderer sr;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sr = gameObject.GetComponent<SpriteRenderer>();
        if (sr == null)
        {
            Destroy(gameObject);
            sprite_list = enemy_type.idle_animation;
            return;
        }
    }

    // Update is called once per frame
    void Update()
    {
        //sr.sprite = sprite_list[frame];
    }

    public void _start_attack(int attack_index)
    {
        frame = 0;
        sprite_list = enemy_type.attacks[attack_index].combos[0].animation;
    }
    public void _start_idle()
    {
        frame = 0;
        sprite_list = enemy_type.idle_animation;
    }
    public void _end()
    {

    }
}
