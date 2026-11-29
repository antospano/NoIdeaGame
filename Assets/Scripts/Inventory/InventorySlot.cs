using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventorySlot : MonoBehaviour
{
    [field: SerializeField] public Image image { get; private set; }
    [field: SerializeField] public TextMeshProUGUI quantity { get; private set; }
    [field: SerializeField] public string itemId { get; private set; }

    public void SetItemId(string id)
    {
        itemId = id;
    }
}
