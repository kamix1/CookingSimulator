using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu()]
public class BurgerRecepiesSO : ScriptableObject
{
    public List<KitchenObjectSO> kitchenObjectSOList;
    public string burgerName;
}
