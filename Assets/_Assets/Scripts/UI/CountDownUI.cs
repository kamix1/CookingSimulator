using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CountDownUI : MonoBehaviour
{
    private const string NUMBER_POPUP_ANIMATOR_VARIABLE = "NumberPopUP";
    [SerializeField] private TextMeshProUGUI countdownText;
    private Animator animator;
    int previusCountdownNumber;
    private void Awake()
    {
        animator = GetComponent<Animator>();
    }
    private void Start()
    {
        KitchenGameManager.Instance.OnStateChanged += Instance_OnStateChanged;
        Hide();
    }

    private void Update()
    {
        int countdownTimerNumber = (int)KitchenGameManager.Instance.GetCountdownTimer();
        countdownText.text = countdownTimerNumber.ToString();
        if(countdownTimerNumber != previusCountdownNumber)
        {
            previusCountdownNumber = countdownTimerNumber;
            animator.SetTrigger(NUMBER_POPUP_ANIMATOR_VARIABLE);
            SoundManager.Instance.PlayCoundownSound();
        }
    }
    private void Instance_OnStateChanged(object sender, System.EventArgs e)
    {

        if (KitchenGameManager.Instance.IsCountdownStarts())
        {
            Show();
        }
        else
        {
            Hide();
        }
    }

    private void Show()
    {
        gameObject.SetActive(true);
    }
    private void Hide()
    {
        gameObject.SetActive(false);
    }
}
