using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeliveryManagerUI : MonoBehaviour
{
    [SerializeField] private Transform container;
    [SerializeField] private Transform recepieTemplate;

    private void Awake()
    {
        recepieTemplate.gameObject.SetActive(false);
    }

    private void Start()
    {
        DeliveryManager.Instance.OnAddingOrder += DeliveryManager_OnAddingOrder;
        DeliveryManager.Instance.OnOrderComplited += DeliveryManager_OnOrderComplited;
        UpdateVisual();
    }

    private void DeliveryManager_OnOrderComplited(object sender, System.EventArgs e)
    {
        UpdateVisual();
    }

    private void DeliveryManager_OnAddingOrder(object sender, System.EventArgs e)
    {
        UpdateVisual();
    }

    private void UpdateVisual()
    {
        foreach(Transform child in container)
        {
            if (child == recepieTemplate) continue;
            else
            {
                Destroy(child.gameObject);
            }
        }

        foreach(BurgerRecepiesSO burgerRecepiesSO in DeliveryManager.Instance.GetWaitingRecepiesSOList())
        {
            Transform recepieTransform = Instantiate(recepieTemplate, container);
            recepieTransform.gameObject.SetActive(true);
            recepieTransform.GetComponent<DeliveryManagerSingleUI>().SetRecepieSO(burgerRecepiesSO);
        }
    }
}
