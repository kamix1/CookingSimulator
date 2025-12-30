using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OptionsMenuUI : MonoBehaviour
{
    public static OptionsMenuUI Instance { get; private set; }

    [SerializeField] private Button soundEffectsButton;
    [SerializeField] private Button musicButton;
    [SerializeField] private Button closeButton;
    [SerializeField] private Button moveUpButton;
    [SerializeField] private Button moveDownButton;
    [SerializeField] private Button moveLeftButton;
    [SerializeField] private Button moveRightButton;
    [SerializeField] private Button interactButton;
    [SerializeField] private Button interactAlternateButton;
    [SerializeField] private Button pauseButton;

    [SerializeField] private TextMeshProUGUI soundEffectText;
    [SerializeField] private TextMeshProUGUI musicText;
    [SerializeField] private TextMeshProUGUI moveUpButtonText;
    [SerializeField] private TextMeshProUGUI moveDownButtonText;
    [SerializeField] private TextMeshProUGUI moveLeftButtonText;
    [SerializeField] private TextMeshProUGUI moveRightButtonText;
    [SerializeField] private TextMeshProUGUI interactButtonText;
    [SerializeField] private TextMeshProUGUI interactAlternateButtonText;
    [SerializeField] private TextMeshProUGUI pauseButtonText;
    [SerializeField] private Transform pressKeyToBindMenu;

    private Action onCloseButtonAction;


    private void Awake()
    {
        Instance = this;
        musicButton.onClick.AddListener(() =>
        {
            MusicManager.Instance.ChangeVolume();
            UpdateVisual();
        });

        soundEffectsButton.onClick.AddListener(() =>
        {
            SoundManager.Instance.ChangeVolume();
            UpdateVisual();
        });

        closeButton.onClick.AddListener(() =>
        {
            Hide();
            onCloseButtonAction();
        });

        moveUpButton.onClick.AddListener(() =>
        {
            RebindBinding(GameInput.Bindings.Move_Up);
        });
        moveDownButton.onClick.AddListener(() =>
        {
            RebindBinding(GameInput.Bindings.Move_Down);
        });
        moveLeftButton.onClick.AddListener(() =>
        {
            RebindBinding(GameInput.Bindings.Move_Left);
        });
        moveRightButton.onClick.AddListener(() =>
        {
            RebindBinding(GameInput.Bindings.Move_Right);
        });
        interactButton.onClick.AddListener(() =>
        {
            RebindBinding(GameInput.Bindings.Interact);
        });
        interactAlternateButton.onClick.AddListener(() =>
        {
            RebindBinding(GameInput.Bindings.InteractAlternate);
        });
        pauseButton.onClick.AddListener(() =>
        {
            RebindBinding(GameInput.Bindings.Pause);
        });

    }

    private void Start()
    {
        KitchenGameManager.Instance.OnUnpaused += Instance_OnUnpaused;
        UpdateVisual();
        Hide();
        HidePressKeyToBindMenu();
    }

    private void Instance_OnUnpaused(object sender, System.EventArgs e)
    {
        Hide();
    }

    private void UpdateVisual()
    {
        soundEffectText.text = "Sound Effects:" + (Mathf.Round(SoundManager.Instance.GetVolume() * 10f));
        musicText.text = "Music:" + (Mathf.Round(MusicManager.Instance.GetVolume() * 10f));


        moveUpButtonText.text = GameInput.Instance.GetBindingText(GameInput.Bindings.Move_Up);
        moveDownButtonText.text = GameInput.Instance.GetBindingText(GameInput.Bindings.Move_Down);
        moveLeftButtonText.text = GameInput.Instance.GetBindingText(GameInput.Bindings.Move_Left);
        moveRightButtonText.text = GameInput.Instance.GetBindingText(GameInput.Bindings.Move_Right);
        interactButtonText.text = GameInput.Instance.GetBindingText(GameInput.Bindings.Interact);
        interactAlternateButtonText.text = GameInput.Instance.GetBindingText(GameInput.Bindings.InteractAlternate);
        pauseButtonText.text = GameInput.Instance.GetBindingText(GameInput.Bindings.Pause);
    }


    public void Show(Action onCloseButtonAction)
    {
        this.onCloseButtonAction = onCloseButtonAction;
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    private void ShowPressKeyToBindMenu()
    {
        pressKeyToBindMenu.gameObject.SetActive(true);
    }

    private void HidePressKeyToBindMenu()
    {
        pressKeyToBindMenu.gameObject.SetActive(false);
    }

    private void RebindBinding(GameInput.Bindings binding)
    {
        ShowPressKeyToBindMenu();
        GameInput.Instance.RebindBindings(binding, () =>
        {
            HidePressKeyToBindMenu();
            UpdateVisual();
        });
    }
}
