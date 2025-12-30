using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerSound : MonoBehaviour
{
    [SerializeField] private Player player;

    private float footStepsTimer;
    private float footStepsTimerMax = 0.1f;

    private void Awake()
    {
        player = GetComponent<Player>();
    }

    private void Update()
    {
        footStepsTimer -= Time.deltaTime;
        if(footStepsTimer < 0f)
        {
            footStepsTimer = footStepsTimerMax;
            if (player.IsWalking())
            {
                float volume = 2f;
                SoundManager.Instance.PlayFootstepsSound(player.transform.position, volume);
            }
        }
    }

}
