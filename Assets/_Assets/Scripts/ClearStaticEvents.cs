using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClearStaticEvents : MonoBehaviour
{
    private void Awake()
    {
        CuttingCounter.ResetStaticData();
        BaseCounter.ResetStaticData();
        TrashCounter.ResetStaticData();
    }
}
