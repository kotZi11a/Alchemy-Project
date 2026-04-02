using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class HUDController : MonoBehaviour, ICancelHandler
{
    [Header("UI Panels")]
    [SerializeField] private HUDInventory inventoryHUD;
    [SerializeField] private GameObject hotBarPanel;

    [Header("Crosshair")]
    [SerializeField] private Image crosshairImage;

    [Header("PlayerInput")]
    [SerializeField] private PlayerInput playerInput;

    private string gameplayLayout = "Gameplay";
    private string inventoryLayout = "Inventory";
    private void Awake()
    {
        // Найти дочерние элементы автоматически, если не назначены
        if (inventoryHUD == null)
            inventoryHUD = transform.Find("Inventory")?.gameObject.GetComponent<HUDInventory>();
        if (hotBarPanel == null)
            hotBarPanel = transform.Find("HotBar")?.gameObject;
        if (crosshairImage == null)
            crosshairImage = transform.Find("Cross")?.GetComponent<Image>();
    }

    private void OnInventory()
    {
        Debug.Log("Press");
        OpenInventory();
    }
    private void OpenInventory()
    {
        inventoryHUD.gameObject.SetActive(true);
        playerInput.SwitchCurrentActionMap(inventoryLayout);
    }
    private void CloseInventory()
    {
        inventoryHUD.gameObject.SetActive(false);
        playerInput.SwitchCurrentActionMap(gameplayLayout);
    }

    public void OnCancel(BaseEventData eventData)
    {
        CloseInventory();
    }
}