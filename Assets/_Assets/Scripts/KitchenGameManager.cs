using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KitchenGameManager : MonoBehaviour
{

    public static KitchenGameManager Instance { get; private set; }
    public event EventHandler OnStateChanged;
    public event EventHandler OnPaused;
    public event EventHandler OnUnpaused;
    private enum State
    {
        WaitUntillCountdown,
        CountdownToStart,
        GameTimer,
        GameOver,
    }

    private State state;
    private float countdownToStart = 3f;
    private float gameTimer;
    private float gameTimerMax = 60f;
    private bool isPaused = false;
    private void Awake()
    {
        Instance = this;
        state = State.WaitUntillCountdown;
    }

    private void Start()
    {
        GameInput.Instance.OnPauseAction += GameInput_OnPauseAction;
        GameInput.Instance.OnInteractAction += GameInput_OnInteractAction;
        
    }

    private void GameInput_OnInteractAction(object sender, EventArgs e)
    {
        if(state == State.WaitUntillCountdown)
        {
            state = State.CountdownToStart;
            OnStateChanged?.Invoke(this, EventArgs.Empty);
        }    
    }

    private void GameInput_OnPauseAction(object sender, EventArgs e)
    {
        TogglePauseMenu();
    }

    
    private void Update()
    {
        switch (state)
        {
            case State.WaitUntillCountdown:

                break;
            case State.CountdownToStart:
                countdownToStart -= Time.deltaTime;
                if (countdownToStart < 0f)
                {
                    gameTimer = gameTimerMax;
                    state = State.GameTimer;
                    OnStateChanged?.Invoke(this, EventArgs.Empty);
                }
                break;
            case State.GameTimer:
                gameTimer -= Time.deltaTime;
                if (gameTimer < 0f)
                {                    
                    state = State.GameOver;
                    OnStateChanged?.Invoke(this, EventArgs.Empty);
                }
                break;
            case State.GameOver:
                
                
                break;
        }
        
    }

    public float GetCountdownTimer()
    {
        return countdownToStart+1;
    }

    public float GetGameTimerNormilized()
    {
        return 1 - (gameTimer / gameTimerMax);
    }
    public bool GameIsPlaying()
    {
        return state == State.GameTimer;
    }
    public bool IsCountdownStarts()
    {
        return state == State.CountdownToStart;
    }
    public bool IsGameOver()
    {
        return state == State.GameOver;
    }


    public void TogglePauseMenu()
    {
        if (!isPaused)
        {
            Time.timeScale = 0f;
            isPaused = true;
            OnPaused?.Invoke(this, EventArgs.Empty);
        }
        else
        {
            Time.timeScale = 1f;
            isPaused = false;
            OnUnpaused?.Invoke(this, EventArgs.Empty);
        }
    }

}