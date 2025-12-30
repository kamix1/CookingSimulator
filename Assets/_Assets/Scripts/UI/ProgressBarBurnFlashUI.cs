using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProgressBarBurnFlashUI : MonoBehaviour
{
    private const string IS_FLASHING = "IsFlashing";
    [SerializeField] StoveCounter stoveCounter;
    private Animator animator;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }
    private void Start()
    {
        stoveCounter.OnProgressChanged += StoveCounter_OnProgressChanged;
        animator.SetBool(IS_FLASHING, false);
    }

    private void StoveCounter_OnProgressChanged(object sender, IHasProgress.OnProgressChangedEventArgs e)
    {
        float showWarningProgress = 0.5f;
        if (stoveCounter.IsBurning() && e.progressNormalized > showWarningProgress)
        {
            animator.SetBool(IS_FLASHING, true);
        }
        else
        {
            animator.SetBool(IS_FLASHING, false);
        }
    }

}
