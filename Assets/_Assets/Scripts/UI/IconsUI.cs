using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IconsUI : MonoBehaviour
{
    [SerializeField] private PlateKitchenObject plateKitchenObject;
    [SerializeField] private Transform iconTemplate;

    private void Start()
    {
        plateKitchenObject.OnAddingIngridient += PlateKitchenObject_OnAddingIngridient;
    }

    private void PlateKitchenObject_OnAddingIngridient(object sender, PlateKitchenObject.OnAddingIngridientEventArgs e)
    {
        UpdateVisual();
    }

    private void UpdateVisual()
    {
        foreach(Transform child in transform)
        {
            if (child == iconTemplate) continue;
            Destroy(child.gameObject); 
        }
        foreach(KitchenObjectSO kitchenObjectSO in plateKitchenObject.GetKitchenObjectSOList())
        {
            Transform iconTransform = Instantiate(iconTemplate, transform);
            iconTransform.gameObject.SetActive(true);
            iconTransform.GetComponent<PlateIconsSingleUI>().SetKitchenIbjectSO(kitchenObjectSO);
        }
    }
}
