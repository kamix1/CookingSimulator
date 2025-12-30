using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameOverScreenUI : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI deliveriesCompleatAmmountText;

    private void Start()
    {
        KitchenGameManager.Instance.OnStateChanged += Instance_OnStateChanged;
        Hide();
    }
    private void Instance_OnStateChanged(object sender, System.EventArgs e)
    {

        if (KitchenGameManager.Instance.IsGameOver())
        {
            Show();
            deliveriesCompleatAmmountText.text = DeliveryManager.Instance.GetDeliveriesAmmount().ToString();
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
