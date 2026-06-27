using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
public class KeyInventoryItem
{
    public KeyTypeSO keyType;
    public int amount;

    public KeyInventoryItem(KeyTypeSO key, int startingAmount)
    {
        keyType = key;
        amount = startingAmount;
    }
}

[CreateAssetMenu(fileName = "NewInventory", menuName = "Inventory/Player Inventory")]
public class PlayerInventory : ScriptableObject
{
    
    public List<KeyInventoryItem> collectedKeys = new List<KeyInventoryItem>();

    /// <summary>
    /// Adds a key of the selected type to the inventory
    /// </summary>
    public void AddKey(KeyTypeSO key, int amountToAdd = 1)
    {
        
        KeyInventoryItem existingItem = collectedKeys.Find(item => item.keyType == key);

        if (existingItem != null)
        {
            existingItem.amount += amountToAdd;
        }
        else
        {
            collectedKeys.Add(new KeyInventoryItem(key, amountToAdd));
        }
    }

    /// <summary>
    /// Checks whether the specified type of key is present in the player's inventory
    /// </summary>
    /// <param name="key">The type of key to search for or check in the inventory</param>
    /// <returns>Returns true if the key exists in the inventory and its quantity is greater than 0; otherwise, returns false</returns>
    public bool HasKey(KeyTypeSO key)
    {
        KeyInventoryItem existingItem = collectedKeys.Find(item => item.keyType == key);
        return existingItem != null && existingItem.amount > 0;
    }

    public int GetKeyCount(KeyTypeSO key)
    {
        KeyInventoryItem existingItem = collectedKeys.Find(item => item.keyType == key);
        if (existingItem != null)
        {
            return existingItem.amount;
        }
        return 0;
    }

    /// <summary>
    /// You can use this function if you want to use up or delete the key upon opening the door
    /// </summary>
    public void RemoveKey(KeyTypeSO key, int amountToRemove = 1)
    {
        KeyInventoryItem existingItem = collectedKeys.Find(item => item.keyType == key);

        if (existingItem != null)
        {
            existingItem.amount -= amountToRemove;
            if (existingItem.amount <= 0)
            {
                collectedKeys.Remove(existingItem);
            }
        }
        else
        {
            Debug.LogWarning($"{key.name} is not in the inventory, but an attempt is being made to delete it");
        }
    }

    public void ClearInventory()
    {
        collectedKeys.Clear();
    }
}