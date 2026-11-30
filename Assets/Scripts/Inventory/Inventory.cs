using System.Collections.Generic;
using TMPro;
using UnityEditor.U2D;
using UnityEngine;
using UnityEngine.UI;

public class Inventory : MonoBehaviour
{
    [SerializeField] private List<InventorySlot> inventoryUISlots;
    [SerializeField] private string itemTag;
    private Dictionary<string, ItemManager> inventorySlots;
    private int lastUISlotIndex = 0;
    public string currentId { get; private set; }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        inventorySlots = new(); 
    }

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
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.tag == itemTag)
        {
            ItemManager itemManager = other.GetComponent<ItemManager>();
            Item item = itemManager.item;

            if (!inventorySlots.ContainsKey(item.id))
            {
                Image currentSlotImage = inventoryUISlots[lastUISlotIndex].image;
                TextMeshProUGUI currentSlotQuantity = inventoryUISlots[lastUISlotIndex].quantity;
                inventoryUISlots[lastUISlotIndex].SetItemId(item.id);

                inventorySlots.Add(item.id, itemManager);
                currentSlotImage.color = Color.white;
                currentSlotImage.sprite = item.image;
                currentSlotQuantity.text = itemManager.quantity.ToString();

                lastUISlotIndex++;
                currentId = item.id;
                Destroy(other.gameObject);
            }
            else
            {
                foreach(InventorySlot slot in inventoryUISlots)
                {
                    if (slot.itemId == item.id)
                    {
                        ItemManager currentItem = inventorySlots.GetValueOrDefault(item.id);
                        currentItem.SetQuantity(currentItem.quantity + itemManager.quantity);
                        slot.quantity.text = currentItem.quantity.ToString();
                        Destroy(other.gameObject);
                        return;
                    }
                }
            }
        }
    }

    public List<InventorySlot> GetInventoryUISlots()
    {
        return inventoryUISlots;
    }

    public Dictionary<string, ItemManager> GetInventorySlots()
    {
        return inventorySlots;
    }

    public void SetCurrentId(string id)
    {
        currentId = id;
    }

    public void DecreaseItemQuantity(string id, int quantity)
    {
        int currentQuantity = inventorySlots.GetValueOrDefault(id).quantity;
        inventorySlots.GetValueOrDefault(id).SetQuantity(currentQuantity - quantity);
    }
}
