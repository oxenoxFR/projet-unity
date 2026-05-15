using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    public List<ItemData> items = new List<ItemData>();

    public void AddItem(ItemData item)
    {
        items.Add(item);

        // On remplace FindObjectType par FindFirstObjectByType (plus récent)
        InventoryManager manager = Object.FindFirstObjectByType<InventoryManager>();

        if (manager != null)
        {
            manager.RefreshUI();
        }
        else
        {
            Debug.LogWarning("InventoryManager introuvable dans la scène !");
        }
    }
}