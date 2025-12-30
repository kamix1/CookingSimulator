using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DeliveryMessageUI : MonoBehaviour
{
    private const string ISDELIVERED = "IsDelivered";

    [SerializeField] private Image background;
    [SerializeField] private Image sprite;
    [SerializeField] private TextMeshProUGUI text;
    [SerializeField] private Color succeedColor;
    [SerializeField] private Color failedColor;
    [SerializeField] private Sprite succeedSprite;
    [SerializeField] private Sprite failedSprite;

    private Animator animator;


    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    private void Start()
    {
        DeliveryManager.Instance.OnOrderSucceed += DeliveryManager_OnOrderSucceed;
        DeliveryManager.Instance.OnOrderWrong += DeliveryManager_OnOrderWrong;
        gameObject.SetActive(false);
    }

    private void DeliveryManager_OnOrderWrong(object sender, System.EventArgs e)
    {
        gameObject.SetActive(true);
        animator.SetTrigger(ISDELIVERED);
        background.color = failedColor;
        sprite.sprite = failedSprite;
        text.text = "DELIVERY\nFAILED";
    }

    private void DeliveryManager_OnOrderSucceed(object sender, System.EventArgs e)
    {
        gameObject.SetActive(true);
        animator.SetTrigger(ISDELIVERED);
        background.color = succeedColor;
        sprite.sprite = succeedSprite;
        text.text = "DELIVERY\nSUCCEED";
    }
}
