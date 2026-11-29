using System;
using System.Collections.Generic;

public class Inventory
{
    private readonly Dictionary<string, int> items = new Dictionary<string, int>();
    private readonly int capacity; // nb max de type d'objets différents

    public event Action<string> ItemAdded;

    public Inventory(int capacity = 6)
    {
        this.capacity = capacity;
    }
    public bool Add(string id, int quantity = 1)
    {
        if (string.IsNullOrEmpty(id) || quantity <= 0) return false;

        if (items.TryGetValue(id, out int current))
        {
            items[id] = current + quantity;
        }
        else
        {
            if (items.Count >= capacity) return false; // inventaire plein
            items[id] = quantity;
        }

        ItemAdded?.Invoke(id);
        return true;
    }

    public bool Has(string id) => items.ContainsKey(id);
    public int Count(string id) => items.TryGetValue(id, out int n) ? n : 0;

    public bool Remove(string id, int quantity = 1)
    {
        if(!Has(id) || quantity <= 0 || items[id] < quantity)
        {
            return false;
        }

        items[id] -= quantity;
        if (items[id] == 0)
        {
            items.Remove(id);
            
        }
        return true;
    }
}
