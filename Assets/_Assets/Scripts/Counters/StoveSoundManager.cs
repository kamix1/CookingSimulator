using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StoveSoundManager : MonoBehaviour
{

    [SerializeField] StoveCounter stoveCounter;
    private AudioSource audioSource;
    private bool isPlaying;
    private bool isWarning;
    private float warningSoundTimer;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void Start()
    {
        stoveCounter.OnStateChanged += StoveCounter_OnStateChanged;
        stoveCounter.OnProgressChanged += StoveCounter_OnProgressChanged;
    }

    private void StoveCounter_OnProgressChanged(object sender, IHasProgress.OnProgressChangedEventArgs e)
    {
        float showWarningProgress = 0.5f;
        isWarning = stoveCounter.IsBurning() && e.progressNormalized > showWarningProgress;       
    }

    private void StoveCounter_OnStateChanged(object sender, StoveCounter.OnStateChangedEventArgs e)
    {
        bool playSound = e.state == StoveCounter.State.Frying || e.state == StoveCounter.State.Fried;
        if (playSound)
        {
            if (isPlaying != true)
            {
                audioSource.Play();
                isPlaying = true;
            }

        }
        else
        {
            
            audioSource.Pause();
            isPlaying = false;
        }

    }

    private void Update()
    {        
        if (isWarning)
        {
            warningSoundTimer -= Time.deltaTime;
            if (warningSoundTimer <= 0f)
            {
                float warningSoundTimerMax = 0.2f;
                warningSoundTimer = warningSoundTimerMax;
                SoundManager.Instance.PlayWarningSound(stoveCounter.transform.position);
            }
            
        }
    }
}
