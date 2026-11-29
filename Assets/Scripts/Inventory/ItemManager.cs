using UnityEngine;

public class ItemManager : MonoBehaviour
{
    [field: SerializeField] public Item item { get; private set; }
    [field: SerializeField] public int quantity { get; private set; }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetQuantity(int quantity)
    {
        this.quantity = quantity;
    }


}
