using UnityEngine;
using UnityEngine.UIElements;
using System.Collections.Generic;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;

    public UIDocument inventoryDoc;
    public PlayerInventory playerInventory;
    public int maxSlots = 5;

    private VisualElement _slotContainer;

    private void Awake()
    {
        if (Instance == null) Instance = this;
    }

    void Start()
    {
        if (inventoryDoc == null) inventoryDoc = GetComponent<UIDocument>();

        if (inventoryDoc != null)
        {
            _slotContainer = inventoryDoc.rootVisualElement.Q<VisualElement>("SlotContainer");

            var root = inventoryDoc.rootVisualElement.Q<VisualElement>("InventoryWindow");
            if (root != null) root.style.display = DisplayStyle.Flex;
        }

        RefreshUI();
    }

    public void Add(ItemData item)
    {
        if (playerInventory != null && playerInventory.items.Count < maxSlots)
        {
            playerInventory.items.Add(item);
            RefreshUI();
        }
    }

    public void RefreshUI()
    {
        if (_slotContainer == null || playerInventory == null) return;

        _slotContainer.Clear();

        for (int i = 0; i < maxSlots; i++)
        {
            VisualElement slot = new VisualElement();
            slot.style.width = 70;
            slot.style.height = 70;
            slot.style.backgroundColor = new Color(0.1f, 0.1f, 0.1f, 0.6f);
            slot.style.marginRight = 10;
            slot.style.borderBottomWidth = 2;
            slot.style.borderBottomColor = new Color(0.5f, 0.5f, 0.5f, 1f);

            if (i < playerInventory.items.Count && playerInventory.items[i] != null)
            {
                if (playerInventory.items[i].icon != null)
                {
                    VisualElement icon = new VisualElement();
                    icon.style.backgroundImage = new StyleBackground(playerInventory.items[i].icon);
                    icon.style.flexGrow = 1;
                    slot.Add(icon);
                }
                slot.style.borderBottomColor = Color.cyan;
            }
            _slotContainer.Add(slot);
        }
    }
}