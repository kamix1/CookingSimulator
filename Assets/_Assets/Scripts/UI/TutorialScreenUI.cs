using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TutorialScreenUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI keyMoveUpText;
    [SerializeField] private TextMeshProUGUI keyMoveDownText;
    [SerializeField] private TextMeshProUGUI keyMoveLeftText;
    [SerializeField] private TextMeshProUGUI keyMoveRightText;
    [SerializeField] private TextMeshProUGUI keyInteractText;
    [SerializeField] private TextMeshProUGUI keyInteractAlternateText;
    [SerializeField] private TextMeshProUGUI keyPauseText;

    private void Start()
    {
        Show();
        UpdateVisual();
        GameInput.Instance.OnRebindBindings += GameInput_OnRebindBindings;
        KitchenGameManager.Instance.OnStateChanged += KitchenGameManager_OnStateChanged;
    }

    private void KitchenGameManager_OnStateChanged(object sender, System.EventArgs e)
    {
        if (KitchenGameManager.Instance.IsCountdownStarts())
        {
            Hide();
        }
    }

    private void GameInput_OnRebindBindings(object sender, System.EventArgs e)
    {
        UpdateVisual();
    }

    private void UpdateVisual()
    {
        keyMoveUpText.text = GameInput.Instance.GetBindingText(GameInput.Bindings.Move_Up);
        keyMoveDownText.text = GameInput.Instance.GetBindingText(GameInput.Bindings.Move_Down);
        keyMoveLeftText.text = GameInput.Instance.GetBindingText(GameInput.Bindings.Move_Left);
        keyMoveRightText.text = GameInput.Instance.GetBindingText(GameInput.Bindings.Move_Right);
        keyInteractText.text = GameInput.Instance.GetBindingText(GameInput.Bindings.Interact);
        keyInteractAlternateText.text = GameInput.Instance.GetBindingText(GameInput.Bindings.InteractAlternate);
        keyPauseText.text = GameInput.Instance.GetBindingText(GameInput.Bindings.Pause);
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
