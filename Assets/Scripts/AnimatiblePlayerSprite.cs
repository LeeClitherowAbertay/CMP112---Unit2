using UnityEngine;
using static TMPro.SpriteAssetUtilities.TexturePacker_JsonArray;

public class AnimatiblePlayerSprite : MonoBehaviour
{
    public SpriteRenderer sr;
    public PlayerType player_type;

    private bool is_idle = true;
    private int current_parry = 0;
    private int frame = 0;
    private float start_time = 0;
    public bool was_hit = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sr = gameObject.GetComponent<SpriteRenderer>();
        if (sr == null)
        {
            Destroy(gameObject);
            return;
        }
        _start_idle();

    }

    // Update is called once per frame
    void Update()
    {
        if (is_idle)
        {
            frame = (Mathf.FloorToInt((Time.time - start_time) * player_type.frames_per_second) % player_type.idle_animation.Count);

            sr.sprite = player_type.idle_animation[frame];
        }
        else
        {
            frame = Mathf.FloorToInt((Time.time - start_time) * player_type.frames_per_second);
            if (was_hit)
            {
                if (frame < player_type.parries[current_parry].hit_animation.Count)
                {
                    sr.sprite = player_type.parries[current_parry].hit_animation[frame];
                }
                else
                {
                    _start_idle();
                }
            }
            else
            {
                if (frame < player_type.parries[current_parry].parry_animation.Count)
                {
                    sr.sprite = player_type.parries[current_parry].parry_animation[frame];
                }
                else
                {
                    _start_idle();
                }
            }
        }
    }

    public void _start_idle()
    {
        is_idle = true;
        start_time = Time.time;
    }

    public void _start_parry(int parry, bool hit)
    {
        Debug.Log(parry);
        if (parry < player_type.parries.Count)
        {
            start_time = Time.time;
            is_idle = false;
            current_parry = parry;
            was_hit = hit;
            if (!was_hit)
            {
                gameObject.GetComponent<AudioSource>().PlayOneShot(player_type.parries[parry].parry_sound);
            }
            else
            {
                gameObject.GetComponent<AudioSource>().PlayOneShot(player_type.parries[parry].hit_sound);
            }
        }
    }
}
