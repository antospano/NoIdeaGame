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
    [SerializeField] private ThrowSliderManager sliderManager;
    public bool hasWeaponInHand { get; private set; } = false;
    private List<InventorySlot> inventoryUISlots;
    private int currentSlot = 0;

    void Start()
    {
        inventoryUISlots = inventory.GetInventoryUISlots();
        inventoryUISlots[currentSlot].gameObject.GetComponent<Image>().color = selectedSlotColor;
    }

    void Update()
    {
        float rawScroll = Mouse.current.scroll.ReadValue().y;

        if (rawScroll != 0)
        {
            int scrollSign = (int)Mathf.Sign(rawScroll);
            int count = inventoryUISlots.Count;
            int nextSlot = (currentSlot + scrollSign + count) % count;

            inventoryUISlots[currentSlot].gameObject.GetComponent<Image>().color = slotColor; 
            currentSlot = nextSlot;
            inventoryUISlots[currentSlot].gameObject.GetComponent<Image>().color = selectedSlotColor;
        }

        string selectedItemId = inventoryUISlots[currentSlot].itemId;

        if (selectedItemId != itemIds.baguetteId) sliderManager.SetSliderValue(0);
        itemsAvailable.baguette.SetActive(selectedItemId == itemIds.baguetteId);
        itemsAvailable.doubleBarrelShotgun.SetActive(selectedItemId == itemIds.doubleBarrelShotgunId);

        hasWeaponInHand = inventoryUISlots[currentSlot].itemId != "";
        Debug.Log("hasweaponinhand: " + hasWeaponInHand);
    }
}
