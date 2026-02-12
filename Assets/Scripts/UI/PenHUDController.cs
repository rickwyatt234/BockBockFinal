using UnityEngine;
using UnityEngine.UI;
using TMPro;

using BockBock.Core.Framework;
using BockBock.Core.DaySystem;
using BockBock.Core.Interaction;

public class PenHUDController : MonoBehaviour
{
    [Header("Top Texts")]
    [SerializeField] private TMP_Text moneyText;
    [SerializeField] private TMP_Text dayText;

    [Header("Buttons")]
    [SerializeField] private Button feedButton;
    [SerializeField] private Button collectEggsButton;
    [SerializeField] private Button petButton;
    [SerializeField] private Button strangleButton;    
    [SerializeField] private Button townButton;
    [SerializeField] private Button endDayButton;

    [Header("Panels")]
    [SerializeField] private GameObject inventoryPanel;
    [SerializeField] private GameObject eggInventoryPanel;
    [SerializeField] private GameObject endDayModalPanel;

    [Header("Modal Buttons")]
    [SerializeField] private Button endDayConfirmButton;
    [SerializeField] private Button endDayCancelButton;

    [Header("Interaction")]
    [SerializeField] private PenInteractionController interactionController;

#region Unity Methods
    private void Awake()
    {
        feedButton.onClick.AddListener(OnFeedButtonClicked);
        collectEggsButton.onClick.AddListener(OnCollectEggsButtonClicked);
        petButton.onClick.AddListener(() => interactionController.SetMode(PenToolMode.Pet));
        strangleButton.onClick.AddListener(() => interactionController.SetMode(PenToolMode.Strangle));
        townButton.onClick.AddListener(OnTownButtonClicked);
        endDayButton.onClick.AddListener(OnEndDayButtonClicked);

        endDayConfirmButton.onClick.AddListener(OnEndDayConfirmButtonClicked);
        endDayCancelButton.onClick.AddListener(() => endDayModalPanel.SetActive(false));

        inventoryPanel.SetActive(false);
        endDayModalPanel.SetActive(false);

        UpdateHUD();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            OnEscapePressed();
        }
    }
#endregion

    public void UpdateHUD()
    {
        var state = GameRoot.Instance.State;
        moneyText.text = $"${state.money}";
        dayText.text = $"Day {30 - state.daysRemaining + 1}";
    }

#region Button Callbacks
    private void OnEscapePressed()
    {
        // Close panels in LIFO order (last opened closes first)
        if (eggInventoryPanel.activeSelf)
        {
            eggInventoryPanel.SetActive(false);
        }
        else if (inventoryPanel.activeSelf)
        {
            inventoryPanel.SetActive(false);
        }
    }
    
    public void OnFeedButtonClicked()
    {
        interactionController.ClearMode();
        inventoryPanel.SetActive(!inventoryPanel.activeSelf);
    }

    public void OnCollectEggsButtonClicked()
    {
        interactionController.ClearMode();
        eggInventoryPanel.SetActive(!eggInventoryPanel.activeSelf);
    }

    private void OnTownButtonClicked()
    {
        interactionController.ClearMode();
        inventoryPanel.SetActive(false);
        endDayModalPanel.SetActive(false);
        GameRoot.Instance.GoToTown();
    }

    private void OnEndDayButtonClicked()
    {
        interactionController.ClearMode();
        inventoryPanel.SetActive(false);
        endDayModalPanel.SetActive(true);
    }

    private void OnEndDayConfirmButtonClicked()
    {
        var state = GameRoot.Instance.State;
        endDayModalPanel.SetActive(false);
        interactionController.ClearMode();
        inventoryPanel.SetActive(false);
        DayResolver.ResolveEndOfDay(state);
        UpdateHUD();
        GameRoot.Instance.GoToResults();
    }
#endregion
}
