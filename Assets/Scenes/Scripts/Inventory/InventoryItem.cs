using System;

[Serializable]
public class InventoryItem
{
    public ItemData itemData;
    public int quantity;

    public InventoryItem(ItemData data, int quantity = 1)
    {
        this.itemData = data;
        this.quantity = quantity;
    }
}
