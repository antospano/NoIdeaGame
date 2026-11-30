using UnityEngine;

public class ItemManager : MonoBehaviour
{
    [field: SerializeField] public Item item { get; private set; }
    [field: SerializeField] public int quantity { get; private set; }

    public void SetQuantity(int quantity)
    {
        this.quantity = quantity;
    }
}
