using UnityEngine;

public class Inventory
{
    private readonly ItemStack[] inventory = new ItemStack[36];
    
    public void ExchangeSlots(int inventoryNumber1, int inventoryNumber2)
    {
        ItemStack tmp = inventory[inventoryNumber1];
        inventory[inventoryNumber1] = inventory[inventoryNumber2];
        inventory[inventoryNumber2] = tmp;
    }

    public ItemStack GetInventoryItem(int inventoryNubmer)
    {
        return inventory[inventoryNubmer];
    }

    public ItemStack[] GetSlotBar()
    {
        ItemStack[] slotBar = new ItemStack[9];
        for (int index = 0;index < 9; index++)
            slotBar[index] = inventory[index];
        return slotBar;
    }

    public ItemStack[] GetInventory()
    {
        return inventory;
    }
}
