using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    public int maxSlots = 20;

    public Dictionary<ItemData, int> items = new Dictionary<ItemData, int>();

    public bool AddItem(ItemData item, int amount = 1)
    {
        if (items.ContainsKey(item))
        {
            items[item] += amount;
            Debug.Log("Добавлено " + amount + " к предмету " + item.itemName);
        }
        else
        {
            if (items.Count >= maxSlots)
            {
                Debug.Log("Инвентарь заполнен!");
                return false;
            }
            items.Add(item, amount);
            Debug.Log("Добавлен предмет: " + item.itemName);
        }

        return true;
    }

    public void RemoveItem(ItemData item, int amount = 1)
    {
        if (!items.ContainsKey(item)) return;

        items[item] -= amount;
        if (items[item] <= 0)
            items.Remove(item);
    }

    public bool HasItem(ItemData item)
    {
        return items.ContainsKey(item);
    }

    public int GetItemAmount(ItemData item)
    {
        if (items.ContainsKey(item))
            return items[item];
        return 0;
    }
}

