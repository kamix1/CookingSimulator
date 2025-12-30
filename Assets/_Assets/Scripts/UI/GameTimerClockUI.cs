using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameTimerClockUI : MonoBehaviour
{
    [SerializeField] Image ClockImage;

    private void Update()
    {
        ClockImage.fillAmount = KitchenGameManager.Instance.GetGameTimerNormilized();
    }
}
