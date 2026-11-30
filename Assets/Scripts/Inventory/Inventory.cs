using System.Collections.Generic;
using TMPro;
using UnityEditor.U2D;
using UnityEngine;
using UnityEngine.UI;

public class Inventory : MonoBehaviour
{
    [SerializeField] private List<InventorySlot> inventoryUISlots;
    [SerializeField] private string itemTag;
    private Dictionary<string, int> inventorySlots = new();
    //private int lastUISlotIndex = 0;
    public string currentId { get; private set; }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        foreach (InventorySlot slot in inventoryUISlots)
        {
            ClearSlotUI(slot);
        }
    }

/*
    // Update is called once per frame
    void Update()
    {
        if (currentId == null) return;

        if (inventorySlots.ContainsKey(currentId) && inventorySlots.GetValueOrDefault(currentId).quantity == 0)
        {
            inventorySlots.Remove(currentId);
        }

        foreach(InventorySlot slot in inventoryUISlots)
        {
            if (inventorySlots.ContainsKey(slot.itemId))
            {
                ItemManager itemManager = inventorySlots.GetValueOrDefault(slot.itemId);
                slot.quantity.text = itemManager.quantity.ToString();
            }
            
            if (!inventorySlots.ContainsKey(slot.itemId))
            {
                slot.quantity.text = "";
                slot.image.sprite = null;
                slot.image.color = new Color(0, 0, 0, 0);
                slot.SetItemId("");
            }
        }
    } */

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(itemTag)) return;

        ItemManager itemManager = other.GetComponent<ItemManager>();
        Item item = itemManager.item;

        if (!inventorySlots.ContainsKey(item.id))
        {
            InventorySlot emptySlot = inventoryUISlots.Find(s => string.IsNullOrEmpty(s.itemId));
            if (emptySlot == null) return;

            inventorySlots.Add(item.id, itemManager.quantity);

            emptySlot.SetItemId(item.id);
            emptySlot.image.color = Color.white;
            emptySlot.image.sprite = item.image;
            emptySlot.quantity.text = itemManager.quantity.ToString();

            Destroy(other.gameObject);
        }
        else
        {
            inventorySlots[item.id] += itemManager.quantity;

            InventorySlot existingSlot = inventoryUISlots.Find(s => s.itemId == item.id);

            if (existingSlot != null)
            {
                existingSlot.quantity.text = inventorySlots[item.id].ToString();
            }

            Destroy(other.gameObject);
        }
    }

    public List<InventorySlot> GetInventoryUISlots()
    {
        return inventoryUISlots;
    }

    public Dictionary<string, int> GetInventorySlots()
    {
        return inventorySlots;
    }

    public void SetCurrentId(string id)
    {
        currentId = id;
    }

    public bool HasItem(string id)
    {
        return !string.IsNullOrEmpty(id) && inventorySlots.ContainsKey(id) && inventorySlots[id] > 0;
    }

    public void DecreaseItemQuantity(string id, int quantity)
    {
        if (!inventorySlots.ContainsKey(id)) return;

        inventorySlots[id] -= quantity;
        InventorySlot slot = inventoryUISlots.Find(s => s.itemId == id);

        if (inventorySlots[id] <= 0)
        {
            inventorySlots.Remove(id);
            if (slot != null) ClearSlotUI(slot);
        }
        else if (slot != null)
        {
            slot.quantity.text = inventorySlots[id].ToString();
        }
    }

    public void ClearSlotUI(InventorySlot slot)
    {
        slot.SetItemId("");
        slot.quantity.text = "";
        slot.image.sprite = null;
        slot.image.color = new Color(0, 0, 0, 0);
    }
}
