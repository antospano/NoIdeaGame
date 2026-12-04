using System;
using System.Collections.Generic;
using FishNet.Object;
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

public class ItemSelectManager : NetworkBehaviour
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

    public override void OnStartClient()
    {
        if (!IsOwner)
        {
            enabled = false;
            return;
        }

        inventoryUISlots = inventory.GetInventoryUISlots();
        inventoryUISlots[currentSlot].gameObject.GetComponent<Image>().color = selectedSlotColor;
    }

    void Update()
    {
        if (!IsOwner) return;

        float rawScroll = Mouse.current.scroll.ReadValue().y;

        if (rawScroll != 0)
        {
            int scrollSign = (int)Mathf.Sign(rawScroll);
            int count = inventoryUISlots.Count;
            int nextSlot = (currentSlot + scrollSign + count) % count;

            inventoryUISlots[currentSlot].gameObject.GetComponent<Image>().color = slotColor; 
            currentSlot = nextSlot;
            inventoryUISlots[currentSlot].gameObject.GetComponent<Image>().color = selectedSlotColor;
            sliderManager.SetSliderValue(0);
        }

        string selectedItemId = inventoryUISlots[currentSlot].itemId;
/*
        itemsAvailable.baguette.SetActive(selectedItemId == itemIds.baguetteId);
        itemsAvailable.doubleBarrelShotgun.SetActive(selectedItemId == itemIds.doubleBarrelShotgunId); */

        ThrowServerRpc(selectedItemId);

        hasWeaponInHand = inventoryUISlots[currentSlot].itemId != "";
    }

    [ServerRpc]
    private void ThrowServerRpc(string selectedItemId)
    {
        ThrowObserversRpc(selectedItemId);
    }

    [ObserversRpc]
    private void ThrowObserversRpc(string selectedItemId)
    {
        itemsAvailable.baguette.SetActive(selectedItemId == itemIds.baguetteId);
        itemsAvailable.doubleBarrelShotgun.SetActive(selectedItemId == itemIds.doubleBarrelShotgunId);
    }
}
