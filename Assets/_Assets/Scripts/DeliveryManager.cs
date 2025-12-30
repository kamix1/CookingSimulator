using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeliveryManager : MonoBehaviour
{
    public event EventHandler OnAddingOrder;
    public event EventHandler OnOrderComplited;
    public event EventHandler OnOrderSucceed;
    public event EventHandler OnOrderWrong;
    public static DeliveryManager Instance { get;private set; }
    [SerializeField] BurgerRecepiesListSO burgerRecepiesListSO;
    private List<BurgerRecepiesSO> waitingBurgerRecepiesSOList;
    private float recepieSpawnTimer;
    private float recepieSpawnTimerMax = 4f;
    private int maxRecipesCount = 5;
    private int compleatedDeliveriesAmmount = 0;
    private void Awake()
    {
        Instance = this;


        waitingBurgerRecepiesSOList = new List<BurgerRecepiesSO>();
    }

    private void Update()
    {
        recepieSpawnTimer -= Time.deltaTime;
        if (recepieSpawnTimer <= 0)
        {
            recepieSpawnTimer = recepieSpawnTimerMax;
            if (KitchenGameManager.Instance.GameIsPlaying() && waitingBurgerRecepiesSOList.Count < maxRecipesCount)
            {
                
                BurgerRecepiesSO burgerRecipeSO = burgerRecepiesListSO.burgerRecepiesSOList[UnityEngine.Random.Range(0, burgerRecepiesListSO.burgerRecepiesSOList.Count)];
                waitingBurgerRecepiesSOList.Add(burgerRecipeSO);
                OnAddingOrder?.Invoke(this, EventArgs.Empty);
            }
        }     
    }

    public void DeliverRecipe(PlateKitchenObject plateKitchenObject)
    {
        for(int i = 0; i<waitingBurgerRecepiesSOList.Count; i++)
        {
            BurgerRecepiesSO waitingRecipeSO = waitingBurgerRecepiesSOList[i];
            if(plateKitchenObject.GetKitchenObjectSOList().Count == waitingRecipeSO.kitchenObjectSOList.Count)
            {
                //HAS THE SAME AMOUNT OF INGRIDIENTS
                bool plateContentMatchesRecipe = true;
                foreach(KitchenObjectSO recipeKitchenObjectSO in waitingRecipeSO.kitchenObjectSOList)
                {
                    //Cycling in all recepie ingridients
                    bool ingridientFound = false;
                    foreach (KitchenObjectSO plateKitchenObjectSO in plateKitchenObject.GetKitchenObjectSOList())
                    {
                        //Cycling in all plate ingridients 
                        if(plateKitchenObjectSO == recipeKitchenObjectSO)
                        {
                            ingridientFound = true;
                            break;
                        }
                    }
                    if (!ingridientFound)
                    {
                        plateContentMatchesRecipe = false;
                        break;
                    }
                }
                if(plateContentMatchesRecipe)
                {
                    //Player delivered correct recepie

                    waitingBurgerRecepiesSOList.RemoveAt(i);
                    compleatedDeliveriesAmmount++;
                    OnOrderSucceed?.Invoke(this, EventArgs.Empty);
                    OnOrderComplited?.Invoke(this, EventArgs.Empty);
                    return;
                }
                
            }
        }
        OnOrderWrong?.Invoke(this, EventArgs.Empty);
        Debug.Log("player delivered wrong recepie");
    }

    public int GetDeliveriesAmmount()
    {
        return compleatedDeliveriesAmmount;
    }
    public List<BurgerRecepiesSO> GetWaitingRecepiesSOList()
    {
        return waitingBurgerRecepiesSOList;
    }
}
