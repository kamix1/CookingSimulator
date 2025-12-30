using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlatesCounter : BaseCounter
{
    public event EventHandler OnPlateSpawn;
    public event EventHandler OnPlateTaken;
    [SerializeField] KitchenObjectSO plateKitchenObjectSO;
    private float plateSpawningTimer;
    private float plateSpawningTimerMax = 4f;
    private int plateSpawnedAmmount;
    private int plateSpawnedMax = 4; 

    private void Update()
    {
        plateSpawningTimer += Time.deltaTime;
        if(KitchenGameManager.Instance.GameIsPlaying() && plateSpawningTimer >= plateSpawningTimerMax)
        {
            plateSpawningTimer = 0f;
            if(plateSpawnedAmmount < plateSpawnedMax)
            {
                plateSpawnedAmmount++;
                OnPlateSpawn?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    public override void Interact(Player player)
    {
        if(!player.HasKitchenObject())
        {
            //player empty handed
            if (plateSpawnedAmmount > 0)
            {
                plateSpawnedAmmount--;
                KitchenObject.SpawnKitchenObject(plateKitchenObjectSO, player);
                OnPlateTaken?.Invoke(this, EventArgs.Empty);
            }
        }
    }
}
