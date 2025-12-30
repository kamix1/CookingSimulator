using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DeliveryManagerSingleUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI burgerName;
    [SerializeField] private Transform iconContainer;
    [SerializeField] private Transform icon;

    private void Awake()
    {
        icon.gameObject.SetActive(false);
    }

    public void SetRecepieSO(BurgerRecepiesSO burgerRecepiesSO)
    {
        burgerName.text = burgerRecepiesSO.burgerName;

        foreach(Transform child in iconContainer)
        {
            if (child == icon) continue;
            else
            {
                Destroy(child.gameObject);
            }
        }

        foreach (KitchenObjectSO kitchenObjectSO in burgerRecepiesSO.kitchenObjectSOList)
        {
            Transform iconTransform = Instantiate(icon, iconContainer);
            iconTransform.gameObject.SetActive(true);
            iconTransform.GetComponent<Image>().sprite = kitchenObjectSO.sprite;
        }

    }
}
