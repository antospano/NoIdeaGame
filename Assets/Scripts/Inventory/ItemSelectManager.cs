using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[Serializable]
public struct ItemInHand
{
    public GameObject baguette;
    public GameObject doubleBarrelShotgun;
}

[Serializable]
public struct ItemInHandId
{
    public string baguetteId;
    public string doubleBarrelShotgunId;
}

public class ItemSelectManager : MonoBehaviour
{
    [SerializeField] private ItemInHand itemsAvailable;
    [SerializeField] private ItemInHandId itemIds;
    [SerializeField] private Inventory inventory;
    [SerializeField] private Color slotColor;
    [SerializeField] private Color selectedSlotColor;
    private List<InventorySlot> inventoryUISlots;
    private Dictionary<string, ItemManager> inventorySlots;
    private int index = 0;
    private int scrollSign = 0;
    private int currentSlot = 0;
    private bool firstItem = true;

    void Start()
    {
        inventoryUISlots = inventory.GetInventoryUISlots();
        inventoryUISlots[index].gameObject.GetComponent<Image>().color = selectedSlotColor;
    }

    void Update()
    {
        float rawScroll = Mouse.current.scroll.ReadValue().y;
        scrollSign = rawScroll == 0 ? 0 : (int)Mathf.Sign(rawScroll);
        
        //index += scrollSign;
        int count = inventoryUISlots.Count;
        index = (index + scrollSign + count) % count;

        if (firstItem && inventory.currentId != null)
        {
            firstItem = false;
            string currentId = inventory.currentId;

            itemsAvailable.baguette.SetActive(currentId == itemIds.baguetteId);
            itemsAvailable.doubleBarrelShotgun.SetActive(currentId == itemIds.doubleBarrelShotgunId);
        }

        if (rawScroll != 0)
        {
            if (currentSlot != index)
            {
                inventoryUISlots[currentSlot].gameObject.GetComponent<Image>().color = slotColor; 
                currentSlot = index;
                inventoryUISlots[currentSlot].gameObject.GetComponent<Image>().color = selectedSlotColor;

                string currentId = inventoryUISlots[currentSlot].itemId;
                inventory.SetCurrentId(currentId);

                itemsAvailable.baguette.SetActive(currentId == itemIds.baguetteId);
                itemsAvailable.doubleBarrelShotgun.SetActive(currentId == itemIds.doubleBarrelShotgunId);
            }
        }

        inventorySlots = inventory.GetInventorySlots();

        if (inventory.currentId != null && !inventorySlots.ContainsKey(inventory.currentId))
        {
            itemsAvailable.baguette.SetActive(false);
            itemsAvailable.doubleBarrelShotgun.SetActive(false);
        }
    }
}
